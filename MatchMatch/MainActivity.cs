using Android.App;
using Android.Widget;
using Android.OS;
using System.Collections.Generic;
using System;
using Android.Graphics;
using Android.Content.PM;
using Xamarin.Forms;
using Xamarin.Essentials;
using Android.Views;
using Android.Gms.Ads;

namespace MatchMatch
{


    [Activity(Label = "MatchMatch", MainLauncher = true, Icon = "@drawable/ic_launcher", ConfigurationChanges = Android.Content.PM.ConfigChanges.Orientation | Android.Content.PM.ConfigChanges.ScreenSize, ParentActivity = typeof(MainActivity))]
    public class MainActivity : Activity
    {
        public static List<string> Used = new List<string>();
        public static List<int> list = new List<int>();
        public static List<int> Tiles = new List<int>();
        public static List<int> Active = new List<int>();

        public static bool T1B = false;
        public static bool T2B = false;
        public static bool T3B = false;
        public static bool T4B = false;
        public static bool T5B = false;
        public static bool T6B = false;
        public static bool T7B = false;
        public static bool T8B = false;
        public static bool T9B = false;
        public static bool T10B = false;
        public static bool T11B = false;
        public static bool T12B = false;
        public static bool T13B = false;
        public static bool T14B = false;
        public static bool T15B = false;
        public static bool T16B = false;
        public static bool T17B = false;
        public static bool T18B = false;
        public static bool T19B = false;
        public static bool T20B = false;
        public static bool T21B = false;
        public static bool T22B = false;
        public static bool T23B = false;
        public static bool T24B = false;
        public static bool T25B = false;
        public static bool T26B = false;
        public static bool T27B = false;
        public static bool T28B = false;
        public static bool T29B = false;
        public static bool T30B = false;
        public static bool T31B = false;
        public static bool T32B = false;
        public static bool T33B = false;
        public static bool T34B = false;
        public static bool T35B = false;
        public static bool T36B = false;
        public static bool T37B = false;
        public static bool T38B = false;
        public static bool T39B = false;
        public static bool T40B = false;
        public static bool T41B = false;
        public static bool T42B = false;
        public static bool T43B = false;
        public static bool T44B = false;
        public static bool T45B = false;
        public static bool T46B = false;
        public static bool T47B = false;
        public static bool T48B = false;
        public static bool T49B = false;
        public static bool T50B = false;

        public static bool T1M = false;
        public static bool T2M = false;
        public static bool T3M = false;
        public static bool T4M = false;
        public static bool T5M = false;
        public static bool T6M = false;
        public static bool T7M = false;
        public static bool T8M = false;
        public static bool T9M = false;
        public static bool T10M = false;
        public static bool T11M = false;
        public static bool T12M = false;
        public static bool T13M = false;
        public static bool T14M = false;
        public static bool T15M = false;
        public static bool T16M = false;
        public static bool T17M = false;
        public static bool T18M = false;
        public static bool T19M = false;
        public static bool T20M = false;
        public static bool T21M = false;
        public static bool T22M = false;
        public static bool T23M = false;
        public static bool T24M = false;
        public static bool T25M = false;
        public static bool T26M = false;
        public static bool T27M = false;
        public static bool T28M = false;
        public static bool T29M = false;
        public static bool T30M = false;
        public static bool T31M = false;
        public static bool T32M = false;
        public static bool T33M = false;
        public static bool T34M = false;
        public static bool T35M = false;
        public static bool T36M = false;
        public static bool T37M = false;
        public static bool T38M = false;
        public static bool T39M = false;
        public static bool T40M = false;
        public static bool T41M = false;
        public static bool T42M = false;
        public static bool T43M = false;
        public static bool T44M = false;
        public static bool T45M = false;
        public static bool T46M = false;
        public static bool T47M = false;
        public static bool T48M = false;
        public static bool T49M = false;
        public static bool T50M = false;
        public static bool TimeB = false;

        public static int T1V = 0;
        public static int T2V = 0;
        public static int T3V = 0;
        public static int T4V = 0;
        public static int T5V = 0;
        public static int T6V = 0;
        public static int T7V = 0;
        public static int T8V = 0;
        public static int T9V = 0;
        public static int T10V = 0;
        public static int T11V = 0;
        public static int T12V = 0;
        public static int T13V = 0;
        public static int T14V = 0;
        public static int T15V = 0;
        public static int T16V = 0;
        public static int T17V = 0;
        public static int T18V = 0;
        public static int T19V = 0;
        public static int T20V = 0;
        public static int T21V = 0;
        public static int T22V = 0;
        public static int T23V = 0;
        public static int T24V = 0;
        public static int T25V = 0;
        public static int T26V = 0;
        public static int T27V = 0;
        public static int T28V = 0;
        public static int T29V = 0;
        public static int T30V = 0;
        public static int T31V = 0;
        public static int T32V = 0;
        public static int T33V = 0;
        public static int T34V = 0;
        public static int T35V = 0;
        public static int T36V = 0;
        public static int T37V = 0;
        public static int T38V = 0;
        public static int T39V = 0;
        public static int T40V = 0;
        public static int T41V = 0;
        public static int T42V = 0;
        public static int T43V = 0;
        public static int T44V = 0;
        public static int T45V = 0;
        public static int T46V = 0;
        public static int T47V = 0;
        public static int T48V = 0;
        public static int T49V = 0;
        public static int T50V = 0;

        public static double MatchCountV = 0;

        public static string Back = "\U0001F02B";
        public static string I1 = "\U0001F022";
        public static string I2 = "\U0001F023";
        public static string I3 = "\U0001F024";
        public static string I4 = "\U0001F025";
        public static string I5 = "\U0001F026";
        public static string I6 = "\U0001F027";
        public static string I7 = "\U0001F028";
        public static string I8 = "\U0001F029";
        public static string I9 = "\U0001F02A";
        public static string I10 = "\U0001F000";
        public static string I11 = "\U0001F001";
        public static string I12 = "\U0001F002";
        public static string I13 = "\U0001F003";
        public static string I14 = "\U0001F004";
        public static string I15 = "\U0001F005";
        public static string I16 = "\U0001F007";
        public static string I17 = "\U0001F008";
        public static string I18 = "\U0001F009";
        public static string I19 = "\U0001F00A";
        public static string I20 = "\U0001F00B";
        public static string I21 = "\U0001F00C";
        public static string I22 = "\U0001F00D";
        public static string I23 = "\U0001F00E";
        public static string I24 = "\U0001F00F";
        public static string I25 = "\U0001F010";

        public static string LeftID = "";
        public static string RightID = "";
        public static int Left = 0;
        public static int Right = 0;
        public static int TXTsize = 0;

        public static Android.Graphics.Typeface Font;
        public static string FontName = "";
        public static string HiScore;

        Xamarin.Forms.NavigationPage navPage = new Xamarin.Forms.NavigationPage
        {
            BarBackgroundColor = Xamarin.Forms.Color.Black,
            BarTextColor = Xamarin.Forms.Color.Black,
        };

        //Top Menu
        /// <summary>
        /// 
        /// </summary>
        /// <param name="menu"></param>
        /// <returns></returns>
        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(Resource.Layout.top_menus, menu);

            return base.OnCreateOptionsMenu(menu);
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            //Toast.MakeText(this, "Action selected: " + item.TitleFormatted,
            //  ToastLength.Short).Show();
            string MenuItem = item.ToString();

            if (MenuItem == "About")
            {
                var Version = AppInfo.VersionString;
                Android.App.AlertDialog.Builder builder = new Android.App.AlertDialog.Builder(this);
                builder.SetTitle("MatchMatch");
                builder.SetMessage(Version + (Char)10 + "Created by Alex Moir" + (Char)10 + "Alex@Moir.pw");
                Android.App.AlertDialog dialog = builder.Create();
                dialog.Show();
            }

            if (MenuItem == "Exit")
            {
                while (true)
                {
                    Android.OS.Process.KillProcess(Android.OS.Process.MyPid());
                }
            }

            return base.OnOptionsItemSelected(item);
        }


        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            Xamarin.Forms.Forms.Init(this, savedInstanceState);

            // Set our view from the "main" layout resource
            SetContentView(Resource.Layout.Main);

            //Android.Graphics.Typeface Font = Android.Graphics.Typeface.CreateFromAsset(Assets, "seguisym.ttf");

            TextView T1 = FindViewById<TextView>(Resource.Id.T1);
            TextView T2 = FindViewById<TextView>(Resource.Id.T2);
            TextView T3 = FindViewById<TextView>(Resource.Id.T3);
            TextView T4 = FindViewById<TextView>(Resource.Id.T4);
            TextView T5 = FindViewById<TextView>(Resource.Id.T5);
            TextView T6 = FindViewById<TextView>(Resource.Id.T6);
            TextView T7 = FindViewById<TextView>(Resource.Id.T7);
            TextView T8 = FindViewById<TextView>(Resource.Id.T8);
            TextView T9 = FindViewById<TextView>(Resource.Id.T9);
            TextView T10 = FindViewById<TextView>(Resource.Id.T10);
            TextView T11 = FindViewById<TextView>(Resource.Id.T11);
            TextView T12 = FindViewById<TextView>(Resource.Id.T12);
            TextView T13 = FindViewById<TextView>(Resource.Id.T13);
            TextView T14 = FindViewById<TextView>(Resource.Id.T14);
            TextView T15 = FindViewById<TextView>(Resource.Id.T15);
            TextView T16 = FindViewById<TextView>(Resource.Id.T16);
            TextView T17 = FindViewById<TextView>(Resource.Id.T17);
            TextView T18 = FindViewById<TextView>(Resource.Id.T18);
            TextView T19 = FindViewById<TextView>(Resource.Id.T19);
            TextView T20 = FindViewById<TextView>(Resource.Id.T20);
            TextView T21 = FindViewById<TextView>(Resource.Id.T21);
            TextView T22 = FindViewById<TextView>(Resource.Id.T22);
            TextView T23 = FindViewById<TextView>(Resource.Id.T23);
            TextView T24 = FindViewById<TextView>(Resource.Id.T24);
            TextView T25 = FindViewById<TextView>(Resource.Id.T25);
            TextView T26 = FindViewById<TextView>(Resource.Id.T26);
            TextView T27 = FindViewById<TextView>(Resource.Id.T27);
            TextView T28 = FindViewById<TextView>(Resource.Id.T28);
            TextView T29 = FindViewById<TextView>(Resource.Id.T29);
            TextView T30 = FindViewById<TextView>(Resource.Id.T30);
            TextView T31 = FindViewById<TextView>(Resource.Id.T31);
            TextView T32 = FindViewById<TextView>(Resource.Id.T32);
            TextView T33 = FindViewById<TextView>(Resource.Id.T33);
            TextView T34 = FindViewById<TextView>(Resource.Id.T34);
            TextView T35 = FindViewById<TextView>(Resource.Id.T35);
            TextView T36 = FindViewById<TextView>(Resource.Id.T36);
            TextView T37 = FindViewById<TextView>(Resource.Id.T37);
            TextView T38 = FindViewById<TextView>(Resource.Id.T38);
            TextView T39 = FindViewById<TextView>(Resource.Id.T39);
            TextView T40 = FindViewById<TextView>(Resource.Id.T40);
            TextView T41 = FindViewById<TextView>(Resource.Id.T41);
            TextView T42 = FindViewById<TextView>(Resource.Id.T42);
            TextView T43 = FindViewById<TextView>(Resource.Id.T43);
            TextView T44 = FindViewById<TextView>(Resource.Id.T44);
            TextView T45 = FindViewById<TextView>(Resource.Id.T45);
            TextView T46 = FindViewById<TextView>(Resource.Id.T46);
            TextView T47 = FindViewById<TextView>(Resource.Id.T47);
            TextView T48 = FindViewById<TextView>(Resource.Id.T48);
            TextView T49 = FindViewById<TextView>(Resource.Id.T49);
            TextView T50 = FindViewById<TextView>(Resource.Id.T50);

            Toolbar toolbar1 = FindViewById<Toolbar>(Resource.Id.toolbar1);
            Toolbar toolbar2 = FindViewById<Toolbar>(Resource.Id.toolbar2);
            Toolbar toolbar3 = FindViewById<Toolbar>(Resource.Id.toolbar3);
            Toolbar toolbar4 = FindViewById<Toolbar>(Resource.Id.toolbar4);
            Toolbar toolbar5 = FindViewById<Toolbar>(Resource.Id.toolbar5);
            Toolbar toolbar6 = FindViewById<Toolbar>(Resource.Id.toolbar6);

            TextView MatchesText = FindViewById<TextView>(Resource.Id.MatchesText);
            TextView MatchCount = FindViewById<TextView>(Resource.Id.MatchCount);
            TextView HiScoreText = FindViewById<TextView>(Resource.Id.HiScoreText);
            TextView HiScoreView = FindViewById<TextView>(Resource.Id.HiScoreView);
            Chronometer chronometer1 = FindViewById<Chronometer>(Resource.Id.Time1);
            Android.Widget.Button NewGame = FindViewById<Android.Widget.Button>(Resource.Id.NewGame);
            Spinner ThemePicker = FindViewById<Spinner>(Resource.Id.ThemePicker);

            //Ads
            var id = "";
            //Ad1
            id = "ca-app-pub-5231401610731728/5064897682";
            Android.Gms.Ads.MobileAds.Initialize(ApplicationContext, id);
            var adView = FindViewById<AdView>(Resource.Id.adView);
            var adRequest = new AdRequest.Builder().Build();
            adView.LoadAd(adRequest);
            //Ad2
            id = "ca-app-pub-5231401610731728/9929501118";
            Android.Gms.Ads.MobileAds.Initialize(ApplicationContext, id);
            var adView2 = FindViewById<AdView>(Resource.Id.adView2);
            var adRequest2 = new AdRequest.Builder().Build();
            adView2.LoadAd(adRequest2);



            Android.Graphics.Color White = (Android.Graphics.Color.White);
            Android.Graphics.Color Green = Android.Graphics.Color.ParseColor("#dbfe87");
            Android.Graphics.Color Yellow = Android.Graphics.Color.ParseColor("#fed766");
            Android.Graphics.Color Red = Android.Graphics.Color.ParseColor("#fe4a49");

            var metric = Resources.DisplayMetrics;
            int widthFull = (int)(metric.WidthPixels);
            int heightFull = (int)(metric.HeightPixels);

            //SizeText
            double ww = widthFull;
            double maxW = 2960;//2960
            ww = Math.Min(ww, maxW);
            double fw = ww * (10 / maxW);
            double fpc = fw * 100 / 20;
            fpc = Math.Round(fpc * 100) / 100;
            int SizeText = Convert.ToInt32(fpc);
            SizeText =  38 - SizeText;
            //if (SizeText < 30)
            //{
            //    SizeText = 30;
            //}
            int width = (int)(metric.WidthPixels / 10.3);
            int height = (int)(metric.HeightPixels / 9);



            T1.Text = "Pick a Theme";
            T2.Text = " ";
            T3.Text = " ";
            T4.Text = " ";
            T5.Text = " ";
            T6.Text = " ";
            T7.Text = " ";
            T8.Text = " ";
            T9.Text = " ";
            T10.Text = " ";
            T11.Text = "Start a New Game";
            T12.Text = " ";
            T13.Text = " ";
            T14.Text = " ";
            T15.Text = " ";
            T16.Text = " ";
            T17.Text = " ";
            T18.Text = " ";
            T19.Text = " ";
            T20.Text = " ";
            T21.Text = "Find All the Matches";
            T22.Text = " ";
            T23.Text = " ";
            T24.Text = " ";
            T25.Text = " ";
            T26.Text = " ";
            T27.Text = " ";
            T28.Text = " ";
            T29.Text = " ";
            T30.Text = " ";
            T31.Text = " ";
            T32.Text = " ";
            T33.Text = " ";
            T34.Text = " ";
            T35.Text = " ";
            T36.Text = " ";
            T37.Text = " ";
            T38.Text = " ";
            T39.Text = " ";
            T40.Text = " ";
            T41.Text = " ";
            T42.Text = " ";
            T43.Text = " ";
            T44.Text = " ";
            T45.Text = " ";
            T46.Text = " ";
            T47.Text = " ";
            T48.Text = " ";
            T49.Text = " ";
            T50.Text = " ";



            chronometer1.Typeface = Font;
            chronometer1.TextSize = SizeText;
            chronometer1.SetTextColor(Yellow);
            MatchesText.Typeface = Font;
            MatchesText.TextSize = SizeText;
            MatchesText.SetTextColor(Yellow);
            MatchCount.Typeface = Font;
            MatchCount.TextSize = SizeText;
            MatchCount.SetTextColor(Yellow);
            HiScoreText.Typeface = Font;
            HiScoreText.TextSize = SizeText;
            HiScoreText.SetTextColor(Yellow);
            HiScoreView.Typeface = Font;
            HiScoreView.TextSize = SizeText;
            HiScoreView.SetTextColor(Yellow);


            toolbar1.LayoutParameters.Height = height;
            toolbar2.LayoutParameters.Height = height;
            toolbar3.LayoutParameters.Height = height;
            toolbar4.LayoutParameters.Height = height;
            toolbar5.LayoutParameters.Height = height;
            toolbar6.LayoutParameters.Height = height;

            T1.LayoutParameters.Height = height;
            T1.LayoutParameters.Width = width;
            T2.LayoutParameters.Height = height;
            T2.LayoutParameters.Width = width;
            T3.LayoutParameters.Height = height;
            T3.LayoutParameters.Width = width;
            T4.LayoutParameters.Height = height;
            T4.LayoutParameters.Width = width;
            T5.LayoutParameters.Height = height;
            T5.LayoutParameters.Width = width;
            T6.LayoutParameters.Height = height;
            T6.LayoutParameters.Width = width;
            T7.LayoutParameters.Height = height;
            T7.LayoutParameters.Width = width;
            T8.LayoutParameters.Height = height;
            T8.LayoutParameters.Width = width;
            T9.LayoutParameters.Height = height;
            T9.LayoutParameters.Width = width;
            T10.LayoutParameters.Height = height;
            T10.LayoutParameters.Width = width;
            T11.LayoutParameters.Height = height;
            T11.LayoutParameters.Width = width;
            T12.LayoutParameters.Height = height;
            T12.LayoutParameters.Width = width;
            T13.LayoutParameters.Height = height;
            T13.LayoutParameters.Width = width;
            T14.LayoutParameters.Height = height;
            T14.LayoutParameters.Width = width;
            T15.LayoutParameters.Height = height;
            T15.LayoutParameters.Width = width;
            T16.LayoutParameters.Height = height;
            T16.LayoutParameters.Width = width;
            T17.LayoutParameters.Height = height;
            T17.LayoutParameters.Width = width;
            T18.LayoutParameters.Height = height;
            T18.LayoutParameters.Width = width;
            T19.LayoutParameters.Height = height;
            T19.LayoutParameters.Width = width;
            T20.LayoutParameters.Height = height;
            T20.LayoutParameters.Width = width;
            T21.LayoutParameters.Height = height;
            T21.LayoutParameters.Width = width;
            T22.LayoutParameters.Height = height;
            T22.LayoutParameters.Width = width;
            T23.LayoutParameters.Height = height;
            T23.LayoutParameters.Width = width;
            T24.LayoutParameters.Height = height;
            T24.LayoutParameters.Width = width;
            T25.LayoutParameters.Height = height;
            T25.LayoutParameters.Width = width;
            T26.LayoutParameters.Height = height;
            T26.LayoutParameters.Width = width;
            T27.LayoutParameters.Height = height;
            T27.LayoutParameters.Width = width;
            T28.LayoutParameters.Height = height;
            T28.LayoutParameters.Width = width;
            T29.LayoutParameters.Height = height;
            T29.LayoutParameters.Width = width;
            T30.LayoutParameters.Height = height;
            T30.LayoutParameters.Width = width;
            T31.LayoutParameters.Height = height;
            T31.LayoutParameters.Width = width;
            T32.LayoutParameters.Height = height;
            T32.LayoutParameters.Width = width;
            T33.LayoutParameters.Height = height;
            T33.LayoutParameters.Width = width;
            T34.LayoutParameters.Height = height;
            T34.LayoutParameters.Width = width;
            T35.LayoutParameters.Height = height;
            T35.LayoutParameters.Width = width;
            T36.LayoutParameters.Height = height;
            T36.LayoutParameters.Width = width;
            T37.LayoutParameters.Height = height;
            T37.LayoutParameters.Width = width;
            T38.LayoutParameters.Height = height;
            T38.LayoutParameters.Width = width;
            T39.LayoutParameters.Height = height;
            T39.LayoutParameters.Width = width;
            T40.LayoutParameters.Height = height;
            T40.LayoutParameters.Width = width;
            T41.LayoutParameters.Height = height;
            T41.LayoutParameters.Width = width;
            T42.LayoutParameters.Height = height;
            T42.LayoutParameters.Width = width;
            T43.LayoutParameters.Height = height;
            T43.LayoutParameters.Width = width;
            T44.LayoutParameters.Height = height;
            T44.LayoutParameters.Width = width;
            T45.LayoutParameters.Height = height;
            T45.LayoutParameters.Width = width;
            T46.LayoutParameters.Height = height;
            T46.LayoutParameters.Width = width;
            T47.LayoutParameters.Height = height;
            T47.LayoutParameters.Width = width;
            T48.LayoutParameters.Height = height;
            T48.LayoutParameters.Width = width;
            T49.LayoutParameters.Height = height;
            T49.LayoutParameters.Width = width;
            T50.LayoutParameters.Height = height;
            T50.LayoutParameters.Width = width;

            T1.LayoutParameters.Width = 1000;
            T11.LayoutParameters.Width = 1000;
            T21.LayoutParameters.Width = 1000;
            T1.Enabled = false;
            T11.Enabled = false;
            T21.Enabled = false;
            T1.SetTextColor(Red);
            T11.SetTextColor(Red);
            T21.SetTextColor(Red);


            List<string> Themes = new List<string>();
            Themes.Add("Mahjong");
            Themes.Add("Emoji");
            Themes.Add("Cards");


            ArrayAdapter ThemeSet = new ArrayAdapter(this, Resource.Layout.spinner_item, Themes);
            ThemePicker.Adapter = ThemeSet;

          

            Action Match = () =>
            {

                if (T1B == true & T1M == false)
                {
                    T1.Enabled = false;
                    T1.SetTextColor(Green);
                    T1M = true;
                    MatchCountV = MatchCountV + .5;

                }
                if (T2B == true & T2M == false)
                {
                    T2.Enabled = false;
                    T2.SetTextColor(Green);
                    T2M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T3B == true & T3M == false)
                {
                    T3.Enabled = false;
                    T3.SetTextColor(Green);
                    T3M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T4B == true & T4M == false)
                {
                    T4.Enabled = false;
                    T4.SetTextColor(Green);
                    T4M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T5B == true & T5M == false)
                {
                    T5.Enabled = false;
                    T5.SetTextColor(Green);
                    T5M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T6B == true & T6M == false)
                {
                    T6.Enabled = false;
                    T6.SetTextColor(Green);
                    T6M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T7B == true & T7M == false)
                {
                    T7.Enabled = false;
                    T7.SetTextColor(Green);
                    T7M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T8B == true & T8M == false)
                {
                    T8.Enabled = false;
                    T8.SetTextColor(Green);
                    T8M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T9B == true & T9M == false)
                {
                    T9.Enabled = false;
                    T9.SetTextColor(Green);
                    T9M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T10B == true & T10M == false)
                {
                    T10.Enabled = false;
                    T10.SetTextColor(Green);
                    T10M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T11B == true & T11M == false)
                {
                    T11.Enabled = false;
                    T11.SetTextColor(Green);
                    T11M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T12B == true & T12M == false)
                {
                    T12.Enabled = false;
                    T12.SetTextColor(Green);
                    T12M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T13B == true & T13M == false)
                {
                    T13.Enabled = false;
                    T13.SetTextColor(Green);
                    T13M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T14B == true & T14M == false)
                {
                    T14.Enabled = false;
                    T14.SetTextColor(Green);
                    T14M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T15B == true & T15M == false)
                {
                    T15.Enabled = false;
                    T15.SetTextColor(Green);
                    T15M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T16B == true & T16M == false)
                {
                    T16.Enabled = false;
                    T16.SetTextColor(Green);
                    T16M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T17B == true & T17M == false)
                {
                    T17.Enabled = false;
                    T17.SetTextColor(Green);
                    T17M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T18B == true & T18M == false)
                {
                    T18.Enabled = false;
                    T18.SetTextColor(Green);
                    T18M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T19B == true & T19M == false)
                {
                    T19.Enabled = false;
                    T19.SetTextColor(Green);
                    T19M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T20B == true & T20M == false)
                {
                    T20.Enabled = false;
                    T20.SetTextColor(Green);
                    T20M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T21B == true & T21M == false)
                {
                    T21.Enabled = false;
                    T21.SetTextColor(Green);
                    T21M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T22B == true & T22M == false)
                {
                    T22.Enabled = false;
                    T22.SetTextColor(Green);
                    T22M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T23B == true & T23M == false)
                {
                    T23.Enabled = false;
                    T23.SetTextColor(Green);
                    T23M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T24B == true & T24M == false)
                {
                    T24.Enabled = false;
                    T24.SetTextColor(Green);
                    T24M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T25B == true & T25M == false)
                {
                    T25.Enabled = false;
                    T25.SetTextColor(Green);
                    T25M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T26B == true & T26M == false)
                {
                    T26.Enabled = false;
                    T26.SetTextColor(Green);
                    T26M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T27B == true & T27M == false)
                {
                    T27.Enabled = false;
                    T27.SetTextColor(Green);
                    T27M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T28B == true & T28M == false)
                {
                    T28.Enabled = false;
                    T28.SetTextColor(Green);
                    T28M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T29B == true & T29M == false)
                {
                    T29.Enabled = false;
                    T29.SetTextColor(Green);
                    T29M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T30B == true & T30M == false)
                {
                    T30.Enabled = false;
                    T30.SetTextColor(Green);
                    T30M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T31B == true & T31M == false)
                {
                    T31.Enabled = false;
                    T31.SetTextColor(Green);
                    T31M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T32B == true & T32M == false)
                {
                    T32.Enabled = false;
                    T32.SetTextColor(Green);
                    T32M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T33B == true & T33M == false)
                {
                    T33.Enabled = false;
                    T33.SetTextColor(Green);
                    T33M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T34B == true & T34M == false)
                {
                    T34.Enabled = false;
                    T34.SetTextColor(Green);
                    T34M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T35B == true & T35M == false)
                {
                    T35.Enabled = false;
                    T35.SetTextColor(Green);
                    T35M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T36B == true & T36M == false)
                {
                    T36.Enabled = false;
                    T36.SetTextColor(Green);
                    T36M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T37B == true & T37M == false)
                {
                    T37.Enabled = false;
                    T37.SetTextColor(Green);
                    T37M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T38B == true & T38M == false)
                {
                    T38.Enabled = false;
                    T38.SetTextColor(Green);
                    T38M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T39B == true & T39M == false)
                {
                    T39.Enabled = false;
                    T39.SetTextColor(Green);
                    T39M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T40B == true & T40M == false)
                {
                    T40.Enabled = false;
                    T40.SetTextColor(Green);
                    T40M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T41B == true & T41M == false)
                {
                    T41.Enabled = false;
                    T41.SetTextColor(Green);
                    T41M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T42B == true & T42M == false)
                {
                    T42.Enabled = false;
                    T42.SetTextColor(Green);
                    T42M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T43B == true & T43M == false)
                {
                    T43.Enabled = false;
                    T43.SetTextColor(Green);
                    T43M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T44B == true & T44M == false)
                {
                    T44.Enabled = false;
                    T44.SetTextColor(Green);
                    T44M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T45B == true & T45M == false)
                {
                    T45.Enabled = false;
                    T45.SetTextColor(Green);
                    T45M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T46B == true & T46M == false)
                {
                    T46.Enabled = false;
                    T46.SetTextColor(Green);
                    T46M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T47B == true & T47M == false)
                {
                    T47.Enabled = false;
                    T47.SetTextColor(Green);
                    T47M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T48B == true & T48M == false)
                {
                    T48.Enabled = false;
                    T48.SetTextColor(Green);
                    T48M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T49B == true & T49M == false)
                {
                    T49.Enabled = false;
                    T49.SetTextColor(Green);
                    T49M = true;
                    MatchCountV = MatchCountV + .5;
                }
                if (T50B == true & T50M == false)
                {
                    T50.Enabled = false;
                    T50.SetTextColor(Green);
                    T50M = true;
                    MatchCountV = MatchCountV + .5;
                }

                MatchCount.Text = MatchCountV.ToString();


                //Complete
                if (MatchCount.Text == "25")
                {
                    chronometer1.Stop();

                    int NewScore = Convert.ToInt32(Math.Round(((SystemClock.ElapsedRealtime() - chronometer1.Base) / 1000.0) - 0.5));
                    int OldScore = Convert.ToInt32(HiScoreView.Text);

                    if (NewScore < OldScore || OldScore == 0)
                    {
                        HiScore = NewScore.ToString();
                        Preferences.Set("HiScore", HiScore);
                        HiScoreView.Text = HiScore.ToString();
                        Toast.MakeText(this, HiScore + "s a New Best!", ToastLength.Long).Show();
                    }
                }

            };

            Action Reset = () =>
            {


                if (T1B == true & T1M == false)
                {
                    T1.Enabled = true;
                    T1B = false;
                    T1.Text = Back;
                }
                if (T2B == true & T2M == false)
                {
                    T2.Enabled = true;
                    T2B = false;
                    T2.Text = Back;
                }
                if (T3B == true & T3M == false)
                {
                    T3.Enabled = true;
                    T3B = false;
                    T3.Text = Back;
                }
                if (T4B == true & T4M == false)
                {
                    T4.Enabled = true;
                    T4B = false;
                    T4.Text = Back;
                }
                if (T5B == true & T5M == false)
                {
                    T5.Enabled = true;
                    T5B = false;
                    T5.Text = Back;
                }
                if (T6B == true & T6M == false)
                {
                    T6.Enabled = true;
                    T6B = false;
                    T6.Text = Back;
                }
                if (T7B == true & T7M == false)
                {
                    T7.Enabled = true;
                    T7B = false;
                    T7.Text = Back;
                }
                if (T8B == true & T8M == false)
                {
                    T8.Enabled = true;
                    T8B = false;
                    T8.Text = Back;
                }
                if (T9B == true & T9M == false)
                {
                    T9.Enabled = true;
                    T9B = false;
                    T9.Text = Back;
                }
                if (T10B == true & T10M == false)
                {
                    T10.Enabled = true;
                    T10B = false;
                    T10.Text = Back;
                }
                if (T11B == true & T11M == false)
                {
                    T11.Enabled = true;
                    T11B = false;
                    T11.Text = Back;
                }
                if (T12B == true & T12M == false)
                {
                    T12.Enabled = true;
                    T12B = false;
                    T12.Text = Back;
                }
                if (T13B == true & T13M == false)
                {
                    T13.Enabled = true;
                    T13B = false;
                    T13.Text = Back;
                }
                if (T14B == true & T14M == false)
                {
                    T14.Enabled = true;
                    T14B = false;
                    T14.Text = Back;
                }
                if (T15B == true & T15M == false)
                {
                    T15.Enabled = true;
                    T15B = false;
                    T15.Text = Back;
                }
                if (T16B == true & T16M == false)
                {
                    T16.Enabled = true;
                    T16B = false;
                    T16.Text = Back;
                }
                if (T17B == true & T17M == false)
                {
                    T17.Enabled = true;
                    T17B = false;
                    T17.Text = Back;
                }
                if (T18B == true & T18M == false)
                {
                    T18.Enabled = true;
                    T18B = false;
                    T18.Text = Back;
                }
                if (T19B == true & T19M == false)
                {
                    T19.Enabled = true;
                    T19B = false;
                    T19.Text = Back;
                }
                if (T20B == true & T20M == false)
                {
                    T20.Enabled = true;
                    T20B = false;
                    T20.Text = Back;
                }
                if (T21B == true & T21M == false)
                {
                    T21.Enabled = true;
                    T21B = false;
                    T21.Text = Back;
                }
                if (T22B == true & T22M == false)
                {
                    T22.Enabled = true;
                    T22B = false;
                    T22.Text = Back;
                }
                if (T23B == true & T23M == false)
                {
                    T23.Enabled = true;
                    T23B = false;
                    T23.Text = Back;
                }
                if (T24B == true & T24M == false)
                {
                    T24.Enabled = true;
                    T24B = false;
                    T24.Text = Back;
                }
                if (T25B == true & T25M == false)
                {
                    T25.Enabled = true;
                    T25B = false;
                    T25.Text = Back;
                }
                if (T26B == true & T26M == false)
                {
                    T26.Enabled = true;
                    T26B = false;
                    T26.Text = Back;
                }
                if (T27B == true & T27M == false)
                {
                    T27.Enabled = true;
                    T27B = false;
                    T27.Text = Back;
                }
                if (T28B == true & T28M == false)
                {
                    T28.Enabled = true;
                    T28B = false;
                    T28.Text = Back;
                }
                if (T29B == true & T29M == false)
                {
                    T29.Enabled = true;
                    T29B = false;
                    T29.Text = Back;
                }
                if (T30B == true & T30M == false)
                {
                    T30.Enabled = true;
                    T30B = false;
                    T30.Text = Back;
                }
                if (T31B == true & T31M == false)
                {
                    T31.Enabled = true;
                    T31B = false;
                    T31.Text = Back;
                }
                if (T32B == true & T32M == false)
                {
                    T32.Enabled = true;
                    T32B = false;
                    T32.Text = Back;
                }
                if (T33B == true & T33M == false)
                {
                    T33.Enabled = true;
                    T33B = false;
                    T33.Text = Back;
                }
                if (T34B == true & T34M == false)
                {
                    T34.Enabled = true;
                    T34B = false;
                    T34.Text = Back;
                }
                if (T35B == true & T35M == false)
                {
                    T35.Enabled = true;
                    T35B = false;
                    T35.Text = Back;
                }
                if (T36B == true & T36M == false)
                {
                    T36.Enabled = true;
                    T36B = false;
                    T36.Text = Back;
                }
                if (T37B == true & T37M == false)
                {
                    T37.Enabled = true;
                    T37B = false;
                    T37.Text = Back;
                }
                if (T38B == true & T38M == false)
                {
                    T38.Enabled = true;
                    T38B = false;
                    T38.Text = Back;
                }
                if (T39B == true & T39M == false)
                {
                    T39.Enabled = true;
                    T39B = false;
                    T39.Text = Back;
                }
                if (T40B == true & T40M == false)
                {
                    T40.Enabled = true;
                    T40B = false;
                    T40.Text = Back;
                }
                if (T41B == true & T41M == false)
                {
                    T41.Enabled = true;
                    T41B = false;
                    T41.Text = Back;
                }
                if (T42B == true & T42M == false)
                {
                    T42.Enabled = true;
                    T42B = false;
                    T42.Text = Back;
                }
                if (T43B == true & T43M == false)
                {
                    T43.Enabled = true;
                    T43B = false;
                    T43.Text = Back;
                }
                if (T44B == true & T44M == false)
                {
                    T44.Enabled = true;
                    T44B = false;
                    T44.Text = Back;
                }
                if (T45B == true & T45M == false)
                {
                    T45.Enabled = true;
                    T45B = false;
                    T45.Text = Back;
                }
                if (T46B == true & T46M == false)
                {
                    T46.Enabled = true;
                    T46B = false;
                    T46.Text = Back;
                }
                if (T47B == true & T47M == false)
                {
                    T47.Enabled = true;
                    T47B = false;
                    T47.Text = Back;
                }
                if (T48B == true & T48M == false)
                {
                    T48.Enabled = true;
                    T48B = false;
                    T48.Text = Back;
                }
                if (T49B == true & T49M == false)
                {
                    T49.Enabled = true;
                    T49B = false;
                    T49.Text = Back;
                }
                if (T50B == true & T50M == false)
                {
                    T50.Enabled = true;
                    T50B = false;
                    T50.Text = Back;
                }
            };

            Action Clean = () =>
            {

                T1M = false;
                T2M = false;
                T3M = false;
                T4M = false;
                T5M = false;
                T6M = false;
                T7M = false;
                T8M = false;
                T9M = false;
                T10M = false;
                T11M = false;
                T12M = false;
                T13M = false;
                T14M = false;
                T15M = false;
                T16M = false;
                T17M = false;
                T18M = false;
                T19M = false;
                T20M = false;
                T21M = false;
                T22M = false;
                T23M = false;
                T24M = false;
                T25M = false;
                T26M = false;
                T27M = false;
                T28M = false;
                T29M = false;
                T30M = false;
                T31M = false;
                T32M = false;
                T33M = false;
                T34M = false;
                T35M = false;
                T36M = false;
                T37M = false;
                T38M = false;
                T39M = false;
                T40M = false;
                T41M = false;
                T42M = false;
                T43M = false;
                T44M = false;
                T45M = false;
                T46M = false;
                T47M = false;
                T48M = false;
                T49M = false;
                T50M = false;
                TimeB = false;

                Used.Clear();
                list.Clear();
                Tiles.Clear();
                Active.Clear();
                Reset();

                chronometer1.Stop();
                chronometer1.Text = "00:00";
                MatchCountV = 0;
                MatchCount.Text = MatchCountV.ToString();

                T1.SetTextColor(Red);
                T2.SetTextColor(Red);
                T3.SetTextColor(Red);
                T4.SetTextColor(Red);
                T5.SetTextColor(Red);
                T6.SetTextColor(Red);
                T7.SetTextColor(Red);
                T8.SetTextColor(Red);
                T9.SetTextColor(Red);
                T10.SetTextColor(Red);
                T11.SetTextColor(Red);
                T12.SetTextColor(Red);
                T13.SetTextColor(Red);
                T14.SetTextColor(Red);
                T15.SetTextColor(Red);
                T16.SetTextColor(Red);
                T17.SetTextColor(Red);
                T18.SetTextColor(Red);
                T19.SetTextColor(Red);
                T20.SetTextColor(Red);
                T21.SetTextColor(Red);
                T22.SetTextColor(Red);
                T23.SetTextColor(Red);
                T24.SetTextColor(Red);
                T25.SetTextColor(Red);
                T26.SetTextColor(Red);
                T27.SetTextColor(Red);
                T28.SetTextColor(Red);
                T29.SetTextColor(Red);
                T30.SetTextColor(Red);
                T31.SetTextColor(Red);
                T32.SetTextColor(Red);
                T33.SetTextColor(Red);
                T34.SetTextColor(Red);
                T35.SetTextColor(Red);
                T36.SetTextColor(Red);
                T37.SetTextColor(Red);
                T38.SetTextColor(Red);
                T39.SetTextColor(Red);
                T40.SetTextColor(Red);
                T41.SetTextColor(Red);
                T42.SetTextColor(Red);
                T43.SetTextColor(Red);
                T44.SetTextColor(Red);
                T45.SetTextColor(Red);
                T46.SetTextColor(Red);
                T47.SetTextColor(Red);
                T48.SetTextColor(Red);
                T49.SetTextColor(Red);
                T50.SetTextColor(Red);
            };

            NewGame.Click += delegate
            {

                SetTheme(ThemePicker.SelectedItem.ToString());

                T1.Enabled = true;
                T11.Enabled = true;
                T21.Enabled = true;

                Clean();


            if (FontName == "seguisym")
            {
                Font = Android.Graphics.Typeface.CreateFromAsset(Assets, "seguisym.ttf");
            }
            if (FontName == "emoji")
            {
                Font = Android.Graphics.Typeface.CreateFromAsset(Assets, "seguisym.ttf");
            }

            T1.LayoutParameters.Width = width;
            T11.LayoutParameters.Width = width;
            T21.LayoutParameters.Width = width;

            TXTsize = TXTsize + SizeText;
            T1.TextSize = TXTsize;
            T2.TextSize = TXTsize;
            T3.TextSize = TXTsize;
            T4.TextSize = TXTsize;
            T5.TextSize = TXTsize;
            T6.TextSize = TXTsize;
            T7.TextSize = TXTsize;
            T8.TextSize = TXTsize;
            T9.TextSize = TXTsize;
            T10.TextSize = TXTsize;
            T11.TextSize = TXTsize;
            T12.TextSize = TXTsize;
            T13.TextSize = TXTsize;
            T14.TextSize = TXTsize;
            T15.TextSize = TXTsize;
            T16.TextSize = TXTsize;
            T17.TextSize = TXTsize;
            T18.TextSize = TXTsize;
            T19.TextSize = TXTsize;
            T20.TextSize = TXTsize;
            T21.TextSize = TXTsize;
            T22.TextSize = TXTsize;
            T23.TextSize = TXTsize;
            T24.TextSize = TXTsize;
            T25.TextSize = TXTsize;
            T26.TextSize = TXTsize;
            T27.TextSize = TXTsize;
            T28.TextSize = TXTsize;
            T29.TextSize = TXTsize;
            T30.TextSize = TXTsize;
            T31.TextSize = TXTsize;
            T32.TextSize = TXTsize;
            T33.TextSize = TXTsize;
            T34.TextSize = TXTsize;
            T35.TextSize = TXTsize;
            T36.TextSize = TXTsize;
            T37.TextSize = TXTsize;
            T38.TextSize = TXTsize;
            T39.TextSize = TXTsize;
            T40.TextSize = TXTsize;
            T41.TextSize = TXTsize;
            T42.TextSize = TXTsize;
            T43.TextSize = TXTsize;
            T44.TextSize = TXTsize;
            T45.TextSize = TXTsize;
            T46.TextSize = TXTsize;
            T47.TextSize = TXTsize;
            T48.TextSize = TXTsize;
            T49.TextSize = TXTsize;
            T50.TextSize = TXTsize;


            T1.Typeface = Font;
            T2.Typeface = Font;
            T3.Typeface = Font;
            T4.Typeface = Font;
            T5.Typeface = Font;
            T6.Typeface = Font;
            T7.Typeface = Font;
            T8.Typeface = Font;
            T9.Typeface = Font;
            T10.Typeface = Font;
            T11.Typeface = Font;
            T12.Typeface = Font;
            T13.Typeface = Font;
            T14.Typeface = Font;
            T15.Typeface = Font;
            T16.Typeface = Font;
            T17.Typeface = Font;
            T18.Typeface = Font;
            T19.Typeface = Font;
            T20.Typeface = Font;
            T21.Typeface = Font;
            T22.Typeface = Font;
            T23.Typeface = Font;
            T24.Typeface = Font;
            T25.Typeface = Font;
            T26.Typeface = Font;
            T27.Typeface = Font;
            T28.Typeface = Font;
            T29.Typeface = Font;
            T30.Typeface = Font;
            T31.Typeface = Font;
            T32.Typeface = Font;
            T33.Typeface = Font;
            T34.Typeface = Font;
            T35.Typeface = Font;
            T36.Typeface = Font;
            T37.Typeface = Font;
            T38.Typeface = Font;
            T39.Typeface = Font;
            T40.Typeface = Font;
            T41.Typeface = Font;
            T42.Typeface = Font;
            T43.Typeface = Font;
            T44.Typeface = Font;
            T45.Typeface = Font;
            T46.Typeface = Font;
            T47.Typeface = Font;
            T48.Typeface = Font;
            T49.Typeface = Font;
            T50.Typeface = Font;



            T1V = 0;
            T2V = 0;
            T3V = 0;
            T4V = 0;
            T5V = 0;
            T6V = 0;
            T7V = 0;
            T8V = 0;
            T9V = 0;
            T10V = 0;
            T11V = 0;
            T12V = 0;
            T13V = 0;
            T14V = 0;
            T15V = 0;
            T16V = 0;
            T17V = 0;
            T18V = 0;
            T19V = 0;
            T20V = 0;
            T21V = 0;
            T22V = 0;
            T23V = 0;
            T24V = 0;
            T25V = 0;
            T26V = 0;
            T27V = 0;
            T28V = 0;
            T29V = 0;
            T30V = 0;
            T31V = 0;
            T32V = 0;
            T33V = 0;
            T34V = 0;
            T35V = 0;
            T36V = 0;
            T37V = 0;
            T38V = 0;
            T39V = 0;
            T40V = 0;
            T41V = 0;
            T42V = 0;
            T43V = 0;
            T44V = 0;
            T45V = 0;
            T46V = 0;
            T47V = 0;
            T48V = 0;
            T49V = 0;
            T50V = 0;

                T1.Text = Back;
                T2.Text = Back;
                T3.Text = Back;
                T4.Text = Back;
                T5.Text = Back;
                T6.Text = Back;
                T7.Text = Back;
                T8.Text = Back;
                T9.Text = Back;
                T10.Text = Back;
                T11.Text = Back;
                T12.Text = Back;
                T13.Text = Back;
                T14.Text = Back;
                T15.Text = Back;
                T16.Text = Back;
                T17.Text = Back;
                T18.Text = Back;
                T19.Text = Back;
                T20.Text = Back;
                T21.Text = Back;
                T22.Text = Back;
                T23.Text = Back;
                T24.Text = Back;
                T25.Text = Back;
                T26.Text = Back;
                T27.Text = Back;
                T28.Text = Back;
                T29.Text = Back;
                T30.Text = Back;
                T31.Text = Back;
                T32.Text = Back;
                T33.Text = Back;
                T34.Text = Back;
                T35.Text = Back;
                T36.Text = Back;
                T37.Text = Back;
                T38.Text = Back;
                T39.Text = Back;
                T40.Text = Back;
                T41.Text = Back;
                T42.Text = Back;
                T43.Text = Back;
                T44.Text = Back;
                T45.Text = Back;
                T46.Text = Back;
                T47.Text = Back;
                T48.Text = Back;
                T49.Text = Back;
                T50.Text = Back;

                
                

                Random rnd = new Random();
                int Total = 50;
                int Half = 0;



                Half = (Total / 2);

                for (int i = 0; i < Half; i++)
                {
                    list.Add(i + 1);
                    list.Add(i + 1);
                }

                for (int i = 0; Used.Count < Total; i++)
                {

                    int RndTile = rnd.Next(Total);
                    bool Check = UsedTile(RndTile.ToString());
                    int[] listArray = list.ToArray();

                    if (Check == false)
                    {
                        Tiles.Add(listArray[RndTile]);
                    }
                }

                int[] TilesArray = Tiles.ToArray();

                T1V = TilesArray[0];
                T2V = TilesArray[1];
                T3V = TilesArray[2];
                T4V = TilesArray[3];
                T5V = TilesArray[4];
                T6V = TilesArray[5];
                T7V = TilesArray[6];
                T8V = TilesArray[7];
                T9V = TilesArray[8];
                T10V = TilesArray[9];
                T11V = TilesArray[10];
                T12V = TilesArray[11];
                T13V = TilesArray[12];
                T14V = TilesArray[13];
                T15V = TilesArray[14];
                T16V = TilesArray[15];
                T17V = TilesArray[16];
                T18V = TilesArray[17];
                T19V = TilesArray[18];
                T20V = TilesArray[19];
                T21V = TilesArray[20];
                T22V = TilesArray[21];
                T23V = TilesArray[22];
                T24V = TilesArray[23];
                T25V = TilesArray[24];
                T26V = TilesArray[25];
                T27V = TilesArray[26];
                T28V = TilesArray[27];
                T29V = TilesArray[28];
                T30V = TilesArray[29];
                T31V = TilesArray[30];
                T32V = TilesArray[31];
                T33V = TilesArray[32];
                T34V = TilesArray[33];
                T35V = TilesArray[34];
                T36V = TilesArray[35];
                T37V = TilesArray[36];
                T38V = TilesArray[37];
                T39V = TilesArray[38];
                T40V = TilesArray[39];
                T41V = TilesArray[40];
                T42V = TilesArray[41];
                T43V = TilesArray[42];
                T44V = TilesArray[43];
                T45V = TilesArray[44];
                T46V = TilesArray[45];
                T47V = TilesArray[46];
                T48V = TilesArray[47];
                T49V = TilesArray[48];
                T50V = TilesArray[49];
            };

            int[] ActiveTiles = Active.ToArray();

            //Check Matches
            var timer = new System.Threading.Timer((e) =>
            {
                Device.BeginInvokeOnMainThread(() =>
                { 
                    if (Active.Count > 1)
                    {
                        ActiveTiles = Active.ToArray();

                        if (TimeB == false)
                        {
                            chronometer1.Base = SystemClock.ElapsedRealtime();
                            chronometer1.Start();
                            TimeB = true;
                        }

                        if (ActiveTiles[0] == ActiveTiles[1])
                        {
                            Match();
                        }
                        else
                        {
                            Reset();
                        }

                        Active.Clear();
                    }
                });
            }, null, TimeSpan.Zero, TimeSpan.FromSeconds(3));

            T1.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T1B == false)
                    {
                        T1.Enabled = false;
                        T1B = true;
                        T1.Text = GetTile(T1V);
                        Active.Add(T1V);
                    }
                    else
                    {
                        T1B = false;
                        T1.Text = Back;
                    }
                }
                //else
                //{
                //    ActiveTiles = Active.ToArray();

                //    if (ActiveTiles[0] == ActiveTiles[1])
                //    {
                //        Match();
                //    }
                //    else
                //    {
                //        Reset();
                //    }

                //    Active.Clear();
                //}
            };

            T2.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T2B == false)
                    {
                        T2.Enabled = false;
                        T2B = true;
                        T2.Text = GetTile(T2V);
                        Active.Add(T2V);
                    }
                    else
                    {
                        T2B = false;
                        T2.Text = Back;
                    }
                }
            };

            T3.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T3B == false)
                    {
                        T3.Enabled = false;
                        T3B = true;
                        T3.Text = GetTile(T3V);
                        Active.Add(T3V);
                    }
                    else
                    {
                        T3B = false;
                        T3.Text = Back;
                    }
                }
            };

            T4.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T4B == false)
                    {
                        T4.Enabled = false;
                        T4B = true;
                        T4.Text = GetTile(T4V);
                        Active.Add(T4V);
                    }
                    else
                    {
                        T4B = false;
                        T4.Text = Back;
                    }
                }
            };

            T5.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T5B == false)
                    {
                        T5.Enabled = false;
                        T5B = true;
                        T5.Text = GetTile(T5V);
                        Active.Add(T5V);
                    }
                    else
                    {
                        T5B = false;
                        T5.Text = Back;
                    }
                }
            };

            T6.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T6B == false)
                    {
                        T6.Enabled = false;
                        T6B = true;
                        T6.Text = GetTile(T6V);
                        Active.Add(T6V);
                    }
                    else
                    {
                        T6B = false;
                        T6.Text = Back;
                    }
                }
            };

            T7.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T7B == false)
                    {
                        T7.Enabled = false;
                        T7B = true;
                        T7.Text = GetTile(T7V);
                        Active.Add(T7V);
                    }
                    else
                    {
                        T7B = false;
                        T7.Text = Back;
                    }
                }
            };

            T8.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T8B == false)
                    {
                        T8.Enabled = false;
                        T8B = true;
                        T8.Text = GetTile(T8V);
                        Active.Add(T8V);
                    }
                    else
                    {
                        T8B = false;
                        T8.Text = Back;
                    }
                }
            };

            T9.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T9B == false)
                    {
                        T9.Enabled = false;
                        T9B = true;
                        T9.Text = GetTile(T9V);
                        Active.Add(T9V);
                    }
                    else
                    {
                        T9B = false;
                        T9.Text = Back;
                    }
                }
            };

            T10.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T10B == false)
                    {
                        T10.Enabled = false;
                        T10B = true;
                        T10.Text = GetTile(T10V);
                        Active.Add(T10V);
                    }
                    else
                    {
                        T10B = false;
                        T10.Text = Back;
                    }
                }
            };

            T11.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T11B == false)
                    {
                        T11.Enabled = false;
                        T11B = true;
                        T11.Text = GetTile(T11V);
                        Active.Add(T11V);
                    }
                    else
                    {
                        T11B = false;
                        T11.Text = Back;
                    }
                }
            };

            T12.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T12B == false)
                    {
                        T12.Enabled = false;
                        T12B = true;
                        T12.Text = GetTile(T12V);
                        Active.Add(T12V);
                    }
                    else
                    {
                        T12B = false;
                        T12.Text = Back;
                    }
                }
            };

            T13.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T13B == false)
                    {
                        T13.Enabled = false;
                        T13B = true;
                        T13.Text = GetTile(T13V);
                        Active.Add(T13V);
                    }
                    else
                    {
                        T13B = false;
                        T13.Text = Back;
                    }
                }
            };

            T14.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T14B == false)
                    {
                        T14.Enabled = false;
                        T14B = true;
                        T14.Text = GetTile(T14V);
                        Active.Add(T14V);
                    }
                    else
                    {
                        T14B = false;
                        T14.Text = Back;
                    }
                }
            };

            T15.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T15B == false)
                    {
                        T15.Enabled = false;
                        T15B = true;
                        T15.Text = GetTile(T15V);
                        Active.Add(T15V);
                    }
                    else
                    {
                        T15B = false;
                        T15.Text = Back;
                    }
                }
            };

            T16.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T16B == false)
                    {
                        T16.Enabled = false;
                        T16B = true;
                        T16.Text = GetTile(T16V);
                        Active.Add(T16V);
                    }
                    else
                    {
                        T16B = false;
                        T16.Text = Back;
                    }
                }
            };

            T17.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T17B == false)
                    {
                        T17.Enabled = false;
                        T17B = true;
                        T17.Text = GetTile(T17V);
                        Active.Add(T17V);
                    }
                    else
                    {
                        T17B = false;
                        T17.Text = Back;
                    }
                }
            };

            T18.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T18B == false)
                    {
                        T18.Enabled = false;
                        T18B = true;
                        T18.Text = GetTile(T18V);
                        Active.Add(T18V);
                    }
                    else
                    {
                        T18B = false;
                        T18.Text = Back;
                    }
                }
            };

            T19.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T19B == false)
                    {
                        T19.Enabled = false;
                        T19B = true;
                        T19.Text = GetTile(T19V);
                        Active.Add(T19V);
                    }
                    else
                    {
                        T19B = false;
                        T19.Text = Back;
                    }
                }
            };

            T20.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T20B == false)
                    {
                        T20.Enabled = false;
                        T20B = true;
                        T20.Text = GetTile(T20V);
                        Active.Add(T20V);
                    }
                    else
                    {
                        T20B = false;
                        T20.Text = Back;
                    }
                }
            };

            T21.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T21B == false)
                    {
                        T21.Enabled = false;
                        T21B = true;
                        T21.Text = GetTile(T21V);
                        Active.Add(T21V);
                    }
                    else
                    {
                        T21B = false;
                        T21.Text = Back;
                    }
                }
            };

            T22.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T22B == false)
                    {
                        T22.Enabled = false;
                        T22B = true;
                        T22.Text = GetTile(T22V);
                        Active.Add(T22V);
                    }
                    else
                    {
                        T22B = false;
                        T22.Text = Back;
                    }
                }
            };

            T23.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T23B == false)
                    {
                        T23.Enabled = false;
                        T23B = true;
                        T23.Text = GetTile(T23V);
                        Active.Add(T23V);
                    }
                    else
                    {
                        T23B = false;
                        T23.Text = Back;
                    }
                }
            };

            T24.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T24B == false)
                    {
                        T24.Enabled = false;
                        T24B = true;
                        T24.Text = GetTile(T24V);
                        Active.Add(T24V);
                    }
                    else
                    {
                        T24B = false;
                        T24.Text = Back;
                    }
                }
            };

            T25.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T25B == false)
                    {
                        T25.Enabled = false;
                        T25B = true;
                        T25.Text = GetTile(T25V);
                        Active.Add(T25V);
                    }
                    else
                    {
                        T25B = false;
                        T25.Text = Back;
                    }
                }
            };

            T26.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T26B == false)
                    {
                        T26.Enabled = false;
                        T26B = true;
                        T26.Text = GetTile(T26V);
                        Active.Add(T26V);
                    }
                    else
                    {
                        T26B = false;
                        T26.Text = Back;
                    }
                }
            };

            T27.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T27B == false)
                    {
                        T27.Enabled = false;
                        T27B = true;
                        T27.Text = GetTile(T27V);
                        Active.Add(T27V);
                    }
                    else
                    {
                        T27B = false;
                        T27.Text = Back;
                    }
                }
            };

            T28.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T28B == false)
                    {
                        T28.Enabled = false;
                        T28B = true;
                        T28.Text = GetTile(T28V);
                        Active.Add(T28V);
                    }
                    else
                    {
                        T28B = false;
                        T28.Text = Back;
                    }
                }
            };

            T29.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T29B == false)
                    {
                        T29.Enabled = false;
                        T29B = true;
                        T29.Text = GetTile(T29V);
                        Active.Add(T29V);
                    }
                    else
                    {
                        T29B = false;
                        T29.Text = Back;
                    }
                }
            };

            T30.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T30B == false)
                    {
                        T30.Enabled = false;
                        T30B = true;
                        T30.Text = GetTile(T30V);
                        Active.Add(T30V);
                    }
                    else
                    {
                        T30B = false;
                        T30.Text = Back;
                    }
                }
            };

            T31.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T31B == false)
                    {
                        T31.Enabled = false;
                        T31B = true;
                        T31.Text = GetTile(T31V);
                        Active.Add(T31V);
                    }
                    else
                    {
                        T31B = false;
                        T31.Text = Back;
                    }
                }
            };

            T32.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T32B == false)
                    {
                        T32.Enabled = false;
                        T32B = true;
                        T32.Text = GetTile(T32V);
                        Active.Add(T32V);
                    }
                    else
                    {
                        T32B = false;
                        T32.Text = Back;
                    }
                }
            };

            T33.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T33B == false)
                    {
                        T33.Enabled = false;
                        T33B = true;
                        T33.Text = GetTile(T33V);
                        Active.Add(T33V);
                    }
                    else
                    {
                        T33B = false;
                        T33.Text = Back;
                    }
                }
            };

            T34.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T34B == false)
                    {
                        T34.Enabled = false;
                        T34B = true;
                        T34.Text = GetTile(T34V);
                        Active.Add(T34V);
                    }
                    else
                    {
                        T34B = false;
                        T34.Text = Back;
                    }
                }
            };

            T35.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T35B == false)
                    {
                        T35.Enabled = false;
                        T35B = true;
                        T35.Text = GetTile(T35V);
                        Active.Add(T35V);
                    }
                    else
                    {
                        T35B = false;
                        T35.Text = Back;
                    }
                }
            };

            T36.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T36B == false)
                    {
                        T36.Enabled = false;
                        T36B = true;
                        T36.Text = GetTile(T36V);
                        Active.Add(T36V);
                    }
                    else
                    {
                        T36B = false;
                        T36.Text = Back;
                    }
                }
            };

            T37.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T37B == false)
                    {
                        T37.Enabled = false;
                        T37B = true;
                        T37.Text = GetTile(T37V);
                        Active.Add(T37V);
                    }
                    else
                    {
                        T37B = false;
                        T37.Text = Back;
                    }
                }
            };

            T38.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T38B == false)
                    {
                        T38.Enabled = false;
                        T38B = true;
                        T38.Text = GetTile(T38V);
                        Active.Add(T38V);
                    }
                    else
                    {
                        T38B = false;
                        T38.Text = Back;
                    }
                }
            };

            T39.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T39B == false)
                    {
                        T39.Enabled = false;
                        T39B = true;
                        T39.Text = GetTile(T39V);
                        Active.Add(T39V);
                    }
                    else
                    {
                        T39B = false;
                        T39.Text = Back;
                    }
                }
            };

            T40.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T40B == false)
                    {
                        T40.Enabled = false;
                        T40B = true;
                        T40.Text = GetTile(T40V);
                        Active.Add(T40V);
                    }
                    else
                    {
                        T40B = false;
                        T40.Text = Back;
                    }
                }
            };

            T41.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T41B == false)
                    {
                        T41.Enabled = false;
                        T41B = true;
                        T41.Text = GetTile(T41V);
                        Active.Add(T41V);
                    }
                    else
                    {
                        T41B = false;
                        T41.Text = Back;
                    }
                }
            };

            T42.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T42B == false)
                    {
                        T42.Enabled = false;
                        T42B = true;
                        T42.Text = GetTile(T42V);
                        Active.Add(T42V);
                    }
                    else
                    {
                        T42B = false;
                        T42.Text = Back;
                    }
                }
            };

            T43.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T43B == false)
                    {
                        T43.Enabled = false;
                        T43B = true;
                        T43.Text = GetTile(T43V);
                        Active.Add(T43V);
                    }
                    else
                    {
                        T43B = false;
                        T43.Text = Back;
                    }
                }
            };

            T44.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T44B == false)
                    {
                        T44.Enabled = false;
                        T44B = true;
                        T44.Text = GetTile(T44V);
                        Active.Add(T44V);
                    }
                    else
                    {
                        T44B = false;
                        T44.Text = Back;
                    }
                }
            };

            T45.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T45B == false)
                    {
                        T45.Enabled = false;
                        T45B = true;
                        T45.Text = GetTile(T45V);
                        Active.Add(T45V);
                    }
                    else
                    {
                        T45B = false;
                        T45.Text = Back;
                    }
                }
            };

            T46.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T46B == false)
                    {
                        T46.Enabled = false;
                        T46B = true;
                        T46.Text = GetTile(T46V);
                        Active.Add(T46V);
                    }
                    else
                    {
                        T46B = false;
                        T46.Text = Back;
                    }
                }
            };

            T47.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T47B == false)
                    {
                        T47.Enabled = false;
                        T47B = true;
                        T47.Text = GetTile(T47V);
                        Active.Add(T47V);
                    }
                    else
                    {
                        T47B = false;
                        T47.Text = Back;
                    }
                }
            };

            T48.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T48B == false)
                    {
                        T48.Enabled = false;
                        T48B = true;
                        T48.Text = GetTile(T48V);
                        Active.Add(T48V);
                    }
                    else
                    {
                        T48B = false;
                        T48.Text = Back;
                    }
                }
            };

            T49.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T49B == false)
                    {
                        T49.Enabled = false;
                        T49B = true;
                        T49.Text = GetTile(T49V);
                        Active.Add(T49V);
                    }
                    else
                    {
                        T49B = false;
                        T49.Text = Back;
                    }
                }
            };

            T50.Click += delegate
            {
                if (Active.Count < 2)
                {
                    if (T50B == false)
                    {
                        T50.Enabled = false;
                        T50B = true;
                        T50.Text = GetTile(T50V);
                        Active.Add(T50V);
                    }
                    else
                    {
                        T50B = false;
                        T50.Text = Back;
                    }
                }
            };
         
        }


        public static bool UsedTile(string Tile)
        {
            //Check if card is in use
            bool Check = true;
            if (Used.Contains(Tile))
            {
                Check = true;
            }
            else
            {
                Used.Add(Tile);
                Check = false;
            }
            return Check;
        }

        public static string SetTheme(string Theme)
        {
            if (Theme == "Cards")
            {
                FontName = "seguisym";
                TXTsize = 27;
                Back = "\U0001F0A0";
                I1 = "\U0001F0A1";
                I2 = "\U0001F0AA";
                I3 = "\U0001F0AB";
                I4 = "\U0001F0AC";
                I5 = "\U0001F0AD";
                I6 = "\U0001F0AE";
                I7 = "\U0001F0B1";
                I8 = "\U0001F0BA";
                I9 = "\U0001F0BB";
                I10 = "\U0001F0BC";
                I11 = "\U0001F0BD";
                I12 = "\U0001F0BE";
                I13 = "\U0001F0CF";
                I14 = "\U0001F0C1";
                I15 = "\U0001F0CA";
                I16 = "\U0001F0CB";
                I17 = "\U0001F0CC";
                I18 = "\U0001F0CD";
                I19 = "\U0001F0CE";
                I20 = "\U0001F0D1";
                I21 = "\U0001F0DA";
                I22 = "\U0001F0DB";
                I23 = "\U0001F0DC";
                I24 = "\U0001F0DD";
                I25 = "\U0001F0DE";
            }

            if (Theme == "Mahjong")
            {
                FontName = "seguisym";
                TXTsize = 28;
                Back = "\U0001F02B";
                I1 = "\U0001F022";
                I2 = "\U0001F023";
                I3 = "\U0001F024";
                I4 = "\U0001F025";
                I5 = "\U0001F026";
                I6 = "\U0001F027";
                I7 = "\U0001F028";
                I8 = "\U0001F029";
                I9 = "\U0001F02A";
                I10 = "\U0001F000";
                I11 = "\U0001F001";
                I12 = "\U0001F002";
                I13 = "\U0001F003";
                I14 = "\U0001F004";
                I15 = "\U0001F005";
                I16 = "\U0001F007";
                I17 = "\U0001F008";
                I18 = "\U0001F009";
                I19 = "\U0001F00A";
                I20 = "\U0001F00B";
                I21 = "\U0001F00C";
                I22 = "\U0001F00D";
                I23 = "\U0001F00E";
                I24 = "\U0001F00F";
                I25 = "\U0001F010";
            }

            if (Theme == "Emoji")
            {
                FontName = "emoji";
                TXTsize = 15;
                Back = "\U0001F611";
                I1 = "\U0001F600";
                I2 = "\U0001F601";
                I3 = "\U0001F602";
                I4 = "\U0001F603";
                I5 = "\U0001F604";
                I6 = "\U0001F605";
                I7 = "\U0001F606";
                I8 = "\U0001F607";
                I9 = "\U0001F608";
                I10 = "\U0001F609";
                I11 = "\U0001F60A";
                I12 = "\U0001F60B";
                I13 = "\U0001F60C";
                I14 = "\U0001F60D";
                I15 = "\U0001F60E";
                I16 = "\U0001F60F";
                I17 = "\U0001F610";
                I18 = "\U0001F619";
                I19 = "\U0001F612";
                I20 = "\U0001F613";
                I21 = "\U0001F614";
                I22 = "\U0001F615";
                I23 = "\U0001F616";
                I24 = "\U0001F617";
                I25 = "\U0001F618";
            }

            return Theme;
        }

        public static string GetTile(int Tile)
        {
            //Check if card is in use
            string Return = "";

            if (Tile == 1)
            {
                Return = I1;
            }
            else if (Tile == 2)
            {
                Return = I2;
            }
            else if (Tile == 3)
            {
                Return = I3;
            }
            else if (Tile == 4)
            {
                Return = I4;
            }
            else if (Tile == 5)
            {
                Return = I5;
            }
            else if (Tile == 6)
            {
                Return = I6;
            }
            else if (Tile == 7)
            {
                Return = I7;
            }
            else if (Tile == 8)
            {
                Return = I8;
            }
            else if (Tile == 9)
            {
                Return = I9;
            }
            else if (Tile == 10)
            {
                Return = I10;
            }
            else if (Tile == 11)
            {
                Return = I11;
            }
            else if (Tile == 12)
            {
                Return = I12;
            }
            else if (Tile == 13)
            {
                Return = I13;
            }
            else if (Tile == 14)
            {
                Return = I14;
            }
            else if (Tile == 15)
            {
                Return = I15;
            }
            else if (Tile == 16)
            {
                Return = I16;
            }
            else if (Tile == 17)
            {
                Return = I17;
            }
            else if (Tile == 18)
            {
                Return = I18;
            }
            else if (Tile == 19)
            {
                Return = I19;
            }
            else if (Tile == 20)
            {
                Return = I20;
            }
            else if (Tile == 21)
            {
                Return = I21;
            }
            else if (Tile == 22)
            {
                Return = I22;
            }
            else if (Tile == 23)
            {
                Return = I23;
            }
            else if (Tile == 24)
            {
                Return = I24;
            }
            else if (Tile == 25)
            {
                Return = I25;
            }
            return Return;
        }
    }


}

