using System;
using System.Collections.Generic;
using System.Media;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace AlarmWPF
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private Ellipse circle;
        private Line hoursHand;
        private Line minutesHand;
        private Line secondsHand;

        private List<DateTime> alarmes = new List<DateTime>();
        private SoundPlayer soundPlayer;
        private DispatcherTimer clignotementTimer;
        private bool clignoter = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();

            circle = new Ellipse
            {
                Width = 300,
                Height = 300,
                Stroke = Brushes.Black,
                StrokeThickness = 3
            };
            CNVClock.Children.Add(circle);

            hoursHand = new Line { Stroke = Brushes.Black, StrokeThickness = 5 };
            minutesHand = new Line { Stroke = Brushes.DarkGray, StrokeThickness = 3 };
            secondsHand = new Line { Stroke = Brushes.Red, StrokeThickness = 2 };

            CNVClock.Children.Add(hoursHand);
            CNVClock.Children.Add(minutesHand);
            CNVClock.Children.Add(secondsHand);

            try
            {
                soundPlayer = new SoundPlayer("Z:\\IHM\\tpihm5\\img\\SonAlarme.wav");
                soundPlayer.Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement son : " + ex.Message);
            }

            clignotementTimer = new DispatcherTimer();
            clignotementTimer.Interval = TimeSpan.FromMilliseconds(500);
            clignotementTimer.Tick += (s, args) =>
            {
                MainGrid.Background = clignoter ? Brushes.Red : Brushes.Green;
                clignoter = !clignoter;
            };

            UpdateClock();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateClock();
            CheckAlarms();
        }

        private void UpdateClock()
        {
            DateTime now = DateTime.Now;
            lblHeure.Content = now.ToString("HH:mm:ss");

            double centerX = circle.Width / 2;
            double centerY = circle.Height / 2;

            double angleSec = Math.PI / 2 - (now.Second * Math.PI / 30);
            DrawHand(secondsHand, centerX, centerY, angleSec, 130);

            double angleMin = Math.PI / 2 - (now.Minute * Math.PI / 30);
            DrawHand(minutesHand, centerX, centerY, angleMin, 110);

            double angleHour = Math.PI / 2 - ((now.Hour % 12 + now.Minute / 60.0) * Math.PI / 6);
            DrawHand(hoursHand, centerX, centerY, angleHour, 80);
        }

        private void DrawHand(Line hand, double cx, double cy, double angle, double length)
        {
            hand.X1 = cx;
            hand.Y1 = cy;
            hand.X2 = cx + Math.Cos(angle) * length;
            hand.Y2 = cy - Math.Sin(angle) * length;
        }

        private void CheckAlarms()
        {
            DateTime now = DateTime.Now;

            foreach (var alarme in alarmes)
            {
                if (now.Hour == alarme.Hour &&
                    now.Minute == alarme.Minute &&
                    now.Second == alarme.Second)
                {
                    DeclencherAlarme();
                }
            }
        }

        private void DeclencherAlarme()
        {
            try
            {
                soundPlayer?.Play(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lecture son : " + ex.Message);
            }

            clignotementTimer.Start();
        }

        private void btnArreter_Click(object sender, RoutedEventArgs e)
        {
            clignotementTimer.Stop();
            MainGrid.Background = Brushes.White;
            soundPlayer?.Stop();
        }

        private void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            int heure;
            int minute;

            bool isHeureValid = int.TryParse(txtHeure.Text, out heure);
            bool isMinuteValid = int.TryParse(txtMinute.Text, out minute);

            if (isHeureValid && isMinuteValid &&
                heure >= 0 && heure < 24 &&
                minute >= 0 && minute < 60)
            {
                DateTime nouvelleAlarme = DateTime.Today
                    .AddHours(heure)
                    .AddMinutes(minute);

                alarmes.Add(nouvelleAlarme);
                lstAlarmes.Items.Add(nouvelleAlarme.ToString("HH:mm:ss"));
            }
            else
            {
                MessageBox.Show("Veuillez entrer une heure et une minute valides.");
            }
        }

        private void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (lstAlarmes.SelectedIndex >= 0)
            {
                int index = lstAlarmes.SelectedIndex;
                alarmes.RemoveAt(index);
                lstAlarmes.Items.RemoveAt(index);
            }
        }
    }
}