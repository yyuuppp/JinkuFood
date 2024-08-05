using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZXing.Common;
using ZXing.QrCode;
using ZXing;

namespace VisualStudioDocking.Model
{
    public class QRCoder
    {
        public Bitmap CreateQrCode(string data, int width, int height)
        {
            //specify desired options
            QrCodeEncodingOptions options = new QrCodeEncodingOptions()
            {
                CharacterSet = "UTF-8",
                DisableECI = true,
                Width = width,
                Height = height
            };

            //create new instance and set properties
            BarcodeWriter writer = new BarcodeWriter()
            {
                Format = BarcodeFormat.QR_CODE,
                Options = options
            };

            //create QR code and return Bitmap
            return writer.Write(data);
        }

        public byte[] GetQrCodeBytes(string data, System.Drawing.Imaging.ImageFormat imgFormat)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                //create QR code and save to file
                using (Bitmap bmp = CreateQrCode(data, 250,250))
                {
                    //save to MemoryStream
                    bmp.Save(ms, imgFormat);
                }

                return ms.ToArray();
            }
        }

        public string GetTextFromQrCode(byte[] qrcodeBytes)
        {
            //specify desired options
            DecodingOptions options = new DecodingOptions()
            {
                CharacterSet = "UTF-8"
            };

            //create new instance and set properties
            BarcodeReader reader = new BarcodeReader() { Options = options };

            using (MemoryStream ms = new MemoryStream(qrcodeBytes))
            {
                using (Bitmap bmp = (Bitmap)Bitmap.FromStream(ms))
                {
                    //decode QR code
                    Result r = reader.Decode(bmp);

                    //return QR code text
                    return r.Text;
                }
            }
        }

        public string GetTextFromQrCode(string filename)
        {
            //specify desired options
            DecodingOptions options = new DecodingOptions()
            {
                CharacterSet = "UTF-8"
            };

            //create new instance and set properties
            BarcodeReader reader = new BarcodeReader() { Options = options };

            //read image and convert to Bitmap
            using (Bitmap bmp = (Bitmap)Bitmap.FromFile(filename))
            {
                //decode QR code
                Result r = reader.Decode(bmp);

                //return QR code text
                return r.Text;
            }
        }

        public void SaveQrCode(string data, string filename, System.Drawing.Imaging.ImageFormat imgFormat)
        {
            //create QR code and save to file
            using (Bitmap bmp = CreateQrCode(data, 250,250 ))
            {
                bmp.Save(filename, imgFormat);
            }
        }
    }
}
