using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web;
using System.Web.SessionState;

namespace review_app
{


    // captcha image handler (Nathan)

    //  every request makes a new random 5 character code, saves it in
    //      session state under "captcha_code", and sends it back as a png
    //  with noise lines and dots so a bot cant just read the text.

    //  Register.aspx shows it with <img src="captcha_image.ashx?...">
    //  and checks what the user typed against the session value.
    //
    //  IRequiresSessionState is needed or Session is null inside a handler
    public class captcha_image : IHttpHandler, IRequiresSessionState
    {

        // no 0/O, 1/I/L so nobody gets stuck on look alike letters
        private const string allowed_chars = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

        private const int code_length = 5;

        private const int image_width = 160;

        private const int image_height = 50;

        // session key, Register.aspx.cs reads the same one
        public const string session_key = "captcha_code";

        private static readonly Random my_random = new Random();

        private static readonly object random_lock = new object();


        public void ProcessRequest(HttpContext context)
        {



            // my_var1 = new code, kept in session for the register page to check
            string my_var1 = make_code();

            context.Session[session_key] = my_var1;

            // my_var2 = png bytes of the picture

            byte[] my_var2 = draw_code(my_var1);

            // never cache, every load has to be a fresh code
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();

            context.Response.ContentType = "image/png";

            context.Response.BinaryWrite(my_var2);
        }


        public bool IsReusable
        {

            get { return false; }
        }



        //  helpers

        // random code from allowed_chars
        private static string make_code()
        {



            char[] my_var1 = new char[code_length];

            lock (random_lock)
            {

                for (int my_var2 = 0; my_var2 < code_length; my_var2++)
                {

                    my_var1[my_var2] = allowed_chars[my_random.Next(allowed_chars.Length)];
                }


            }

            return new string(my_var1);
        }


        // draws the code with each letter tilted a little plus noise on top
        private static byte[] draw_code(string code)
        {

            using (Bitmap my_var1 = new Bitmap(image_width, image_height))

            using (Graphics my_var2 = Graphics.FromImage(my_var1))
            using (Font my_var3 = new Font("Arial", 22, FontStyle.Bold))
            {
                my_var2.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                my_var2.Clear(Color.FromArgb(235, 240, 245));

                lock (random_lock)
                {
                    // letters, each one moved and rotated a bit
                    for (int my_var4 = 0; my_var4 < code.Length; my_var4++)
                    {
                        float my_var5 = 12 + my_var4 * 29;

                        float my_var6 = 7 + my_random.Next(-5, 6);

                        float my_var7 = my_random.Next(-25, 26);

                        my_var2.TranslateTransform(my_var5 + 10, my_var6 + 15);

                        my_var2.RotateTransform(my_var7);

                        using (Brush my_var8 = new SolidBrush(Color.FromArgb(my_random.Next(20, 100), my_random.Next(20, 100), my_random.Next(80, 160))))
                        {
                            my_var2.DrawString(code[my_var4].ToString(), my_var3, my_var8, -10, -15);
                        }

                        my_var2.ResetTransform();
                    }

                    // noise lines across the textt
                    for (int my_var4 = 0; my_var4 < 6; my_var4++)
                    {


                        using (Pen my_var9 = new Pen(Color.FromArgb(my_random.Next(100, 200), my_random.Next(100, 200), my_random.Next(100, 200)), 1.5f))
                        {


                            my_var2.DrawLine(my_var9,

                                my_random.Next(image_width), my_random.Next(image_height),
                                my_random.Next(image_width), my_random.Next(image_height));
                        }
                    }

                    // noise dots

                    for (int my_var4 = 0; my_var4 < 120; my_var4++)
                    {


                        my_var1.SetPixel(my_random.Next(image_width), my_random.Next(image_height), Color.Gray);
                    }

                }

                using (MemoryStream my_var10 = new MemoryStream())
                {

                    my_var1.Save(my_var10, ImageFormat.Png);

                    return my_var10.ToArray();
                }



            }
        }

    }
}
