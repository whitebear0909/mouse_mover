using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NewMouseMover
{
    public partial class MouseMover : Form
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int X, int Y);

        private readonly System.Windows.Forms.Timer moveTimer;
        private readonly System.Windows.Forms.Timer returnTimer;

        private POINT originalPosition;

        public MouseMover()
        {
            InitializeComponent();

            Text = "Mouse Mover";
            Size = new Size(420, 300);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            CreateControls();

            moveTimer = new System.Windows.Forms.Timer();
            moveTimer.Tick += MoveTimer_Tick;

            returnTimer = new System.Windows.Forms.Timer();
            returnTimer.Interval = 500;
            returnTimer.Tick += ReturnTimer_Tick;
        }

        private Label statusLabel;
        private NumericUpDown intervalInput;
        private Button startButton;
        private Button stopButton;

        private void CreateControls()
        {
            Label titleLabel = new Label
            {
                Text = "Mouse Mover",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                AutoSize = true,
                Left = 105,
                Top = 25
            };

            Label intervalLabel = new Label
            {
                Text = "Move every:",
                AutoSize = true,
                Left = 70,
                Top = 95
            };

            intervalInput = new NumericUpDown
            {
                Left = 165,
                Top = 90,
                Width = 80,
                Minimum = 1,
                Maximum = 3600,
                Value = 20
            };

            Label secondsLabel = new Label
            {
                Text = "seconds",
                AutoSize = true,
                Left = 255,
                Top = 95
            };

            startButton = new Button
            {
                Text = "Start",
                Left = 75,
                Top = 140,
                Width = 110,
                Height = 40
            };

            stopButton = new Button
            {
                Text = "Stop",
                Left = 215,
                Top = 140,
                Width = 110,
                Height = 40,
                Enabled = false
            };

            statusLabel = new Label
            {
                Text = "Status: Stopped",
                AutoSize = true,
                Left = 135,
                Top = 210
            };

            startButton.Click += StartButton_Click;
            stopButton.Click += StopButton_Click;

            Controls.Add(titleLabel);
            Controls.Add(intervalLabel);
            Controls.Add(intervalInput);
            Controls.Add(secondsLabel);
            Controls.Add(startButton);
            Controls.Add(stopButton);
            Controls.Add(statusLabel);
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            int seconds = (int)intervalInput.Value;

            moveTimer.Interval = seconds * 1000;
            moveTimer.Start();

            startButton.Enabled = false;
            stopButton.Enabled = true;
            intervalInput.Enabled = false;

            statusLabel.Text = "Status: Running";

            // Move once immediately for testing
            MoveMouse();
        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            moveTimer.Stop();
            returnTimer.Stop();

            startButton.Enabled = true;
            stopButton.Enabled = false;
            intervalInput.Enabled = true;

            statusLabel.Text = "Status: Stopped";
        }

        private void MoveTimer_Tick(object sender, EventArgs e)
        {
            MoveMouse();
        }

        private void MoveMouse()
        {
            if (!GetCursorPos(out originalPosition))
            {
                statusLabel.Text = "Could not read mouse position";
                return;
            }

            bool moved = SetCursorPos(
                originalPosition.X + 50,
                originalPosition.Y
            );

            if (!moved)
            {
                statusLabel.Text = "Mouse movement failed";
                return;
            }

            statusLabel.Text =
                $"Moved: {DateTime.Now:HH:mm:ss}";

            returnTimer.Start();
        }

        private void ReturnTimer_Tick(object sender, EventArgs e)
        {
            returnTimer.Stop();

            SetCursorPos(
                originalPosition.X,
                originalPosition.Y
            );
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}