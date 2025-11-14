using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QRCoder;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing;
using Classes;
using static System.Net.Mime.MediaTypeNames;

namespace ManagerClasses
{
    public class QRManager
    {
        public QRManager()
        { }

        public string GenerateQRCode(string data)
        {
            using (var qrGenerator = new QRCoder.QRCodeGenerator())
            {
                var qrCodeData = qrGenerator.CreateQrCode(data, QRCoder.QRCodeGenerator.ECCLevel.Q);
                using (var qrCode = new QRCode(qrCodeData))
                {
                    using (var qrCodeImage = qrCode.GetGraphic(20))
                    {
                        using (var ms = new MemoryStream())
                        {
                            qrCodeImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            string base64String = Convert.ToBase64String(ms.ToArray());
                            return $"data:image/png;base64,{base64String}";
                        }
                    }
                }
            }
        }
    }
}