using System;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Text.RegularExpressions;
using ZXing;
using OpenCvSharp;
using Tesseract;

public class ContentExtractorController : Controller
{
    // ==============================
    // Upload Page
    // ==============================
    [HttpGet]
    [Route("GETUPL")]
    public ActionResult Upload()
    {
        return View("GETUPL");
    }
    [HttpPost]
    [Route("TOUPL")]
    public ActionResult Upload(HttpPostedFileBase imageFile)
    {
        if (imageFile == null || imageFile.ContentLength == 0)
        {
            ViewBag.SerialNumber = "No file selected";
            return View("GETUPL");
        }

        // Ensure Uploads folder exists
        string uploadDir = Server.MapPath("~/Uploads");
        Directory.CreateDirectory(uploadDir);

        // Delete old files first
        CleanupOldUploads(uploadDir, 15); // delete files older than 30 minutes

        // Save new file
        string savedFileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
        string savedPath = Path.Combine(uploadDir, savedFileName);
        imageFile.SaveAs(savedPath);

        // Pass image URL to view
        ViewBag.UploadedImage = Url.Content("~/Uploads/" + savedFileName);

        try
        {
            float confidence;
            string serialNumber = ExtractSerialSmart(savedPath, out confidence);

            ViewBag.SerialNumber = serialNumber;
            ViewBag.Confidence = confidence.ToString("P1");
        }
        catch (Exception ex)
        {
            ViewBag.SerialNumber = "ERROR: " + ex.Message;
            ViewBag.Confidence = "0%";
        }

        return View("GETUPL");
    }

    // ==============================
    // OCR + Preprocessing
    // ==============================
    private string RunTesseractOcr(string imagePath, out float confidence)
    {
        confidence = 0;

        string tessDataPath = Server.MapPath("~/tessdata");
        using (var engine = new TesseractEngine(tessDataPath, "eng", EngineMode.Default))
        {
            engine.SetVariable("tessedit_char_whitelist", "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789");
            engine.DefaultPageSegMode = PageSegMode.SingleBlock;

            using (var img = Pix.LoadFromFile(imagePath))
            using (var page = engine.Process(img))
            {
                confidence = page.GetMeanConfidence();

                string text = page.GetText()
                    .Replace(" ", "")
                    .Replace("\n", "")
                    .Replace("\r", "");

                Match match = Regex.Match(text, @"\d{5}[A-Z]{3}\d{6}");
                if (!match.Success)
                    return "";

                return FixSerial(match.Value);
            }
        }
    }

    private string FixSerial(string raw)
    {
        char[] chars = raw.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (i < 5 || i >= 8)
                chars[i] = FixDigit(chars[i]);
            else
                chars[i] = FixLetter(chars[i]);
        }
        return new string(chars);
    }

    private char FixDigit(char c)
    {
        switch (c)
        {
            case 'O': return '0';
            case 'I': return '1';
            case 'S': return '5';
            case 'B': return '8';
            default: return c;
        }
    }

    private char FixLetter(char c)
    {
        switch (c)
        {
            case '0': return 'O';
            case '1': return 'I';
            case '5': return 'S';
            case '8': return 'B';
            default: return c;
        }
    }

    private string ReadBarcode(string imagePath)
    {
        var reader = new BarcodeReader();
        using (var bmp = new System.Drawing.Bitmap(imagePath))
        {
            var result = reader.Decode(bmp);
            return result != null ? result.Text : null;
        }
    }

    private string AutoCropSerialArea(string imagePath)
    {
        string cropPath = Path.Combine(Path.GetDirectoryName(imagePath), "crop_" + Path.GetFileName(imagePath));

        using (var src = Cv2.ImRead(imagePath))
        using (var gray = new Mat())
        using (var bin = new Mat())
        {
            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.GaussianBlur(gray, gray, new Size(5, 5), 0);
            Cv2.Threshold(gray, bin, 0, 255, ThresholdTypes.BinaryInv | ThresholdTypes.Otsu);

            Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(30, 5));
            Cv2.MorphologyEx(bin, bin, MorphTypes.Close, kernel);

            Cv2.FindContours(bin, out Point[][] contours, out HierarchyIndex[] hierarchy,
                RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            OpenCvSharp.Rect bestRect = new OpenCvSharp.Rect(0, 0, src.Width, src.Height);
            double maxArea = 0;

            foreach (var c in contours)
            {
                OpenCvSharp.Rect r = Cv2.BoundingRect(c);
                double area = r.Width * r.Height;
                if (area > maxArea && r.Width > src.Width * 0.4)
                {
                    maxArea = area;
                    bestRect = r;
                }
            }

            using (var cropped = new Mat(src, bestRect))
            {
                Cv2.ImWrite(cropPath, cropped);
            }
        }

        return cropPath;
    }

    private string ExtractSerialSmart(string imagePath, out float confidence)
    {
        confidence = 0;

        string barcode = ReadBarcode(imagePath);
        if (IsValidSerial(barcode))
        {
            confidence = 1.0f;
            return barcode;
        }

        string cropped = AutoCropSerialArea(imagePath);
        string serial = RunTesseractOcr(cropped, out confidence);

        return string.IsNullOrEmpty(serial) ? "Serial not found" : serial;
    }

    private bool IsValidSerial(string s)
    {
        return !string.IsNullOrEmpty(s) && Regex.IsMatch(s, @"^\d{5}[A-Z]{3}\d{6}$");
    }


    private void CleanupOldUploads(string folderPath, int minutesOld = 30)
    {
        if (!Directory.Exists(folderPath))
            return;

        var files = Directory.GetFiles(folderPath);
        foreach (var file in files)
        {
            try
            {
                var creationTime = System.IO.File.GetCreationTime(file);
                if ((DateTime.Now - creationTime).TotalMinutes > minutesOld)
                {
                    System.IO.File.Delete(file);
                }
            }
            catch
            {
                // ignore any file deletion errors
            }
        }
    }

}
