using Microsoft.Maui.Controls.Shapes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Devices.Sensors;

namespace GSCFieldApp.Models
{
    public class EasterEggs
    {
        //Some initial variables
        private bool _mosquitoMoving = true;
        private double _previousMagnitude = 0.0;
        private Image _mosquitoImage = null;
        private static Random rand = new Random();

        public EasterEggs() { }

        /// <summary>
        /// Will add some random squashed mosquitoes on screen from a given parent control
        /// and will make them sort of fly through screen, going out and coming back in.
        /// Additionnaly tapping the mosquito will stop it and show a squished mosquito image instead.
        /// </summary>
        /// <param name="r"></param>
        public async Task ShowMosquito(Grid inParentPanel, int r = 0)
        {
            //Get initial random number for showing or not the mosquito (4% chances)
            if (r == 0)
            {
                r = rand.Next(0, 100);
            }

            int mosquitoCount = 1; //random.Next(1, 3);

            if (r >= 40 && r <= 44)
            {
                while (mosquitoCount > 0)
                {

                    //Set initial location, within form/grid area
                    int X = 0;
                    int Y = 0;
                    X = ((int)(rand.Next(0, Convert.ToInt16(inParentPanel.Window.Width))));
                    Y = ((int)(rand.Next(0, Convert.ToInt16(inParentPanel.Window.Height))));

                    //Create mosquito image
                    ImageSource mosquitoSourceImage = ImageSource.FromFile("mosquito.png");
                    _mosquitoImage = new Image
                    {
                        TranslationX = X,
                        TranslationY = Y,

                        Source = mosquitoSourceImage,
                        HeightRequest = 60,
                        WidthRequest = 60,
                        IsVisible = true,
                        ZIndex = 10000,
                        Opacity = 1.0,
                    };

                    //Add a tap event so user can tap it to make it stop moving around
                    TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
                    tapGestureRecognizer.Tapped += (s, e) =>
                    {
                        StopMosquito();
                    };
                    _mosquitoImage.GestureRecognizers.Add(tapGestureRecognizer);

                    //Add a slap function to kill the mosquito
                    Accelerometer.ReadingChanged += Accelerometer_ReadingChanged;
                    if (Accelerometer.IsSupported && !Accelerometer.IsMonitoring)
                    {
                        Accelerometer.Start(SensorSpeed.Game);
                    }

                    //Add to grid and force refresh
                    inParentPanel.Children.Add(_mosquitoImage);
                    inParentPanel.InvalidateMeasure();

                    //Make it fly around
                    await MoveImage(_mosquitoImage, inParentPanel.Width, inParentPanel.Height);

                    //Decrease count
                    mosquitoCount--;
                }


            }
        }

        /// <summary>
        /// Meant to detect a sudden slap on the screen, which would make the mosquito stop
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Accelerometer_ReadingChanged(object sender, AccelerometerChangedEventArgs e)
        {
            //Calculate magnitude of change from a possible slap
            double changeMagnitude = Math.Sqrt(
                Math.Pow(e.Reading.Acceleration.X, 2) +
                Math.Pow(e.Reading.Acceleration.Y, 2) +
                Math.Pow(e.Reading.Acceleration.Z, 2));

            double magnitudeDifference = Math.Abs(changeMagnitude - _previousMagnitude);
            _previousMagnitude = changeMagnitude;

            if (magnitudeDifference > 1.5)
            {
                StopMosquito();
            }
        }

        /// <summary>
        /// Will control the mosquito flying image through the screen
        /// </summary>
        /// <param name="image"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        private async Task MoveImage(Image image, double width, double height)
        {
            try
            {
                int x = (int)image.AnchorX;
                int y = (int)image.AnchorY;
                int vx = 0;
                int vy = 0;

                //path variance
                int thetaDegree = rand.Next(1, 360);
                int xs = rand.Next(-10, 10);
                while (xs == 0)
                {
                    xs = rand.Next(-10, 10);
                }
                int ys = rand.Next(-Math.Abs(xs - 1), Math.Abs(xs - 1));
                while (ys == 0 || ys == xs)
                {
                    ys = rand.Next(-Math.Abs(xs - 1), Math.Abs(xs - 1));
                }

                vx = (int)(Math.Cos(thetaDegree * Math.PI / 180) * xs);
                vy = (int)(Math.Sin(thetaDegree * Math.PI / 180) * ys);
                if (vx == 0)
                {
                    vx = 4;
                }
                if (vy == 0)
                {
                    vy = 3;
                }

                // Adjust these limits to match your screen/container size
                double maxX = width - image.Width;
                double maxY = height - image.Height;

                while (_mosquitoMoving)
                {

                    //Calculate move
                    x += vx;
                    y += vy;

                    //make sure it bounces back in
                    if (x < -maxX || x > maxX)
                    {
                        vx = -vx;
                    }
                    if (y < -maxY || y > maxY)
                    {
                        vy = -vy;
                    }

                    //Set new placement
                    image.TranslationX = x;
                    image.TranslationY = y;

                    //Slow down a bit the movement
                    await Task.Delay(15);

                }
            }
            catch (Exception)
            {
                StopMosquito();
            }

        }

        /// <summary>
        /// Stop the mosquito movement and accelerometer at the same time 
        /// and show the bloodied version of it
        /// </summary>
        private void StopMosquito()
        {
            if (_mosquitoMoving)
            {
                //Make it stop moving
                _mosquitoMoving = false;
                _mosquitoImage.Source = ImageSource.FromFile("mosquito_b.png");
                _mosquitoImage.Rotation = rand.Next(0, 360);

            }
        }
    }
}
