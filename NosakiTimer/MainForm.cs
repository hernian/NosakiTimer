using System.Collections.ObjectModel;
using System.Media;

namespace NosakiTimer
{
    public partial class MainForm : Form
    {
        private const string START_BUTTON_TEXT = "▶";
        private const string STOP_BUTTON_TEXT = "■";
        private const string TIME_ZERO_TEXT = "00:00";
        private const int COUNT_DOWN_TIMER_INTERVAL = 1000;
        private const int COUNT_DOWN_MINS = 45;
        private const int COUNT_DOWN_COUNT = COUNT_DOWN_MINS * 60 * 1000 / COUNT_DOWN_TIMER_INTERVAL;
        private const int BLINK_TIMER_INTERVAL = 500;
        private const int BLINK_COUNT = 20;
        private readonly Color COLOR_NORMAL_TEXT = Color.Black;
        private readonly Color COLOR_BLINK_LIGHT_TEXT = Color.Red;
        private readonly Color COLOR_BLINK_DARK_TEXT = Color.DarkRed;
        private readonly SoundPlayer _soundPlayer = new SoundPlayer(Properties.Resources.AlarmAudio);

        private int _downCount = 0;
        private int _blinkCount = 0;

        public MainForm()
        {
            InitializeComponent();
            timerCountDown.Interval = COUNT_DOWN_TIMER_INTERVAL;
            timerBlink.Interval = BLINK_TIMER_INTERVAL;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.IsLocationSaved)
            {
                this.Location = Properties.Settings.Default.WindowLocation;
            }
            UpdateRemainTimeSpan();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerCountDown.Stop();
            Properties.Settings.Default.WindowLocation = this.Location;
            Properties.Settings.Default.IsLocationSaved = true;
            Properties.Settings.Default.Save();
        }


        private void ButtonAction_Click(object sender, EventArgs e)
        {
            if (timerCountDown.Enabled)
            {
                StopCountDown();
            }
            else
            {
                StartCountDown();
            }
        }

        private void StartCountDown()
        {
            StopBlinking();
            _downCount = COUNT_DOWN_COUNT;
            UpdateRemainTimeSpan();
            buttonAction.Text = STOP_BUTTON_TEXT;
            timerCountDown.Start();
        }

        private void StopCountDown()
        {
            timerCountDown.Stop();
            buttonAction.Text = START_BUTTON_TEXT;
        }

        private void UpdateRemainTimeSpan()
        {
            var mins = _downCount / 60;
            var secs = _downCount % 60;
            var timeSpanText = $"{mins:D2}:{secs:D2}";
            labelRemainTimeSpan.Text = timeSpanText;
        }
        private void TimerCountDown_Tick(object sender, EventArgs e)
        {
            if (_downCount > 0)
            {
                _downCount--;
            }
            UpdateRemainTimeSpan();
            if (_downCount > 0)
            {
                return;
            }
            StopCountDown();
            _soundPlayer.Play();
            StartBlinking();
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x84;
            const int WM_NCLBUTTONDBLCLK = 0xA3;
            const int HTCAPTION = 2;

            // 全面をタイトルバー扱いにしているため、ダブルクリック時に WM_NCLBUTTONDBLCLK が来ると最大化される。
            // ここでダブルクリック（非クライアント領域のダブルクリック）を無視して最大化を防ぐ。
            if (m.Msg == WM_NCLBUTTONDBLCLK)
            {
                m.Result = IntPtr.Zero;
                this.Close();
                return;
            }

            if (m.Msg == WM_NCHITTEST)
            {
                m.Result = (IntPtr)HTCAPTION;
                return;
            }

            base.WndProc(ref m);
        }

        private void StartBlinking()
        {
            _blinkCount = BLINK_COUNT;
            if (_blinkCount % 2 == 0)
            {
                labelRemainTimeSpan.ForeColor = COLOR_BLINK_LIGHT_TEXT;
            }
            else
            {
                labelRemainTimeSpan.ForeColor = COLOR_BLINK_DARK_TEXT;
            }
            timerBlink.Start();
        }

        private void StopBlinking()
        {
            timerBlink.Stop();
            labelRemainTimeSpan.ForeColor = COLOR_NORMAL_TEXT;
        }

        private void TimerBlink_Tick(object sender, EventArgs e)
        {
            _blinkCount--;
            if (_blinkCount <= 0)
            {
                timerBlink.Stop();
                labelRemainTimeSpan.ForeColor = COLOR_NORMAL_TEXT;
                return;
            }

            if (_blinkCount % 2 == 0)
            {
                labelRemainTimeSpan.ForeColor = COLOR_BLINK_LIGHT_TEXT;
            }
            else
            {
                labelRemainTimeSpan.ForeColor = COLOR_BLINK_DARK_TEXT;
            }
        }
    }
}
