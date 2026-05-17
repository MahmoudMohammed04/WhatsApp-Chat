using MVC_Project2.Models.Enums;

namespace MVC_Project2.Managers.Helper
{
    public static class FileTypeDetector
    {
        public static FileTypeEnum? GetFileType(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            using var reader = new BinaryReader(stream);

            var bytes = reader.ReadBytes(16);

            // PNG
            if (bytes.Length >= 4 &&
                bytes[0] == 0x89 &&
                bytes[1] == 0x50 &&
                bytes[2] == 0x4E &&
                bytes[3] == 0x47)
                return FileTypeEnum.PNG;

            // JPG
            if (bytes.Length >= 3 &&
                bytes[0] == 0xFF &&
                bytes[1] == 0xD8 &&
                bytes[2] == 0xFF)
                return FileTypeEnum.JPG;

            // GIF
            if (bytes.Length >= 3 &&
                bytes[0] == 0x47 &&
                bytes[1] == 0x49 &&
                bytes[2] == 0x46)
                return FileTypeEnum.GIF;

            // PDF
            if (bytes.Length >= 4 &&
                bytes[0] == 0x25 &&
                bytes[1] == 0x50 &&
                bytes[2] == 0x44 &&
                bytes[3] == 0x46)
                return FileTypeEnum.PDF;

            // MP3 (ID3 or MPEG frame)
            if (bytes.Length >= 3 &&
               ((bytes[0] == 0x49 && bytes[1] == 0x44 && bytes[2] == 0x33) ||
                (bytes[0] == 0xFF && (bytes[1] & 0xE0) == 0xE0)))
                return FileTypeEnum.MP3;

            // MP4 (ftyp)
            if (bytes.Length >= 8 &&
                bytes[4] == 0x66 &&
                bytes[5] == 0x74 &&
                bytes[6] == 0x79 &&
                bytes[7] == 0x70)
                return FileTypeEnum.MP4;

            // AVI (RIFF....AVI)
            if (bytes.Length >= 12 &&
                bytes[0] == 0x52 && // R
                bytes[1] == 0x49 && // I
                bytes[2] == 0x46 && // F
                bytes[3] == 0x46 && // F
                bytes[8] == 0x41 && // A
                bytes[9] == 0x56 && // V
                bytes[10] == 0x49)  // I
                return FileTypeEnum.AVI;

            // WAV (RIFF....WAVE)
            if (bytes.Length >= 12 &&
                bytes[0] == 0x52 &&
                bytes[1] == 0x49 &&
                bytes[2] == 0x46 &&
                bytes[3] == 0x46 &&
                bytes[8] == 0x57 &&
                bytes[9] == 0x41 &&
                bytes[10] == 0x56 &&
                bytes[11] == 0x45)
                return FileTypeEnum.WAV;

            // FLAC
            if (bytes.Length >= 4 &&
                bytes[0] == 0x66 &&
                bytes[1] == 0x4C &&
                bytes[2] == 0x61 &&
                bytes[3] == 0x43)
                return FileTypeEnum.FLAC;

            // MPG (MPEG video)
            if (bytes.Length >= 4 &&
                bytes[0] == 0x00 &&
                bytes[1] == 0x00 &&
                bytes[2] == 0x01 &&
                (bytes[3] == 0xBA || bytes[3] == 0xB3))
                return FileTypeEnum.MPG;

            // DOC (old Word) – OLE Compound File
            if (bytes.Length >= 8 &&
                bytes[0] == 0xD0 &&
                bytes[1] == 0xCF &&
                bytes[2] == 0x11 &&
                bytes[3] == 0xE0)
                return FileTypeEnum.DOC; // or DOC if you rename it

            // DOCX / PPT (ZIP based)
            if (bytes.Length >= 4 &&
                bytes[0] == 0x50 &&
                bytes[1] == 0x4B &&
                bytes[2] == 0x03 &&
                bytes[3] == 0x04)
            {
                // ZIP container (DOCX / PPTX)
                var extension = Path.GetExtension(file.FileName).ToLower();

                if (extension == ".docx")
                    return FileTypeEnum.DOCX;

                if (extension == ".pptx" || extension == ".ppt")
                    return FileTypeEnum.PPT;
            }

            return null; // Unknown file
        }

        public static bool IsImage(IFormFile image)
        {
            var fileType = GetFileType(image);
            return fileType == FileTypeEnum.PNG || fileType == FileTypeEnum.JPG || fileType == FileTypeEnum.GIF;
        }
    }

}
