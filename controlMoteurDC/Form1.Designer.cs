namespace controlMoteurDC
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            buttonConnect = new Button();
            labelPort = new Label();
            labelTemperature = new Label();
            labelSamples = new Label();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonDisconnect = new Button();
            reconnectTimer = new System.Windows.Forms.Timer(components);
            comboBoxPorts = new ComboBox();
            textBoxCommand = new TextBox();
            numericUpDownValue = new NumericUpDown();
            labelCommand = new Label();
            labelValue = new Label();
            buttonSend = new Button();
            textBoxResponse = new TextBox();
            label1 = new Label();
            buttonCW = new Button();
            buttonCCW = new Button();
            buttonStop = new Button();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownValue).BeginInit();
            SuspendLayout();
            // 
            // buttonConnect
            // 
            buttonConnect.Location = new Point(294, 17);
            buttonConnect.Name = "buttonConnect";
            buttonConnect.Size = new Size(75, 23);
            buttonConnect.TabIndex = 0;
            buttonConnect.Text = "Connecter";
            buttonConnect.UseVisualStyleBackColor = true;
            buttonConnect.Click += buttonConnect_Click;
            // 
            // labelPort
            // 
            labelPort.AutoSize = true;
            labelPort.Location = new Point(147, 21);
            labelPort.Name = "labelPort";
            labelPort.Size = new Size(62, 15);
            labelPort.TabIndex = 1;
            labelPort.Text = "Port com :";
            // 
            // labelTemperature
            // 
            labelTemperature.AutoSize = true;
            labelTemperature.Location = new Point(548, 21);
            labelTemperature.Name = "labelTemperature";
            labelTemperature.Size = new Size(92, 15);
            labelTemperature.TabIndex = 3;
            labelTemperature.Text = "Temperature : ...";
            labelTemperature.Click += labelTemperature_Click;
            // 
            // labelSamples
            // 
            labelSamples.AutoSize = true;
            labelSamples.Location = new Point(574, 40);
            labelSamples.Name = "labelSamples";
            labelSamples.Size = new Size(66, 15);
            labelSamples.TabIndex = 4;
            labelSamples.Text = "Mesures : 0";
            // 
            // chart1
            // 
            chart1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chart1.BackColor = Color.PowderBlue;
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(226, 102);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(471, 316);
            chart1.TabIndex = 5;
            chart1.Text = "chart1";
            // 
            // buttonDisconnect
            // 
            buttonDisconnect.Location = new Point(375, 17);
            buttonDisconnect.Name = "buttonDisconnect";
            buttonDisconnect.Size = new Size(75, 23);
            buttonDisconnect.TabIndex = 6;
            buttonDisconnect.Text = "Déconnecte";
            buttonDisconnect.UseVisualStyleBackColor = true;
            buttonDisconnect.Click += buttonDisconnect_Click;
            // 
            // reconnectTimer
            // 
            reconnectTimer.Interval = 2000;
            reconnectTimer.Tick += ReconnectTimer_Tick;
            // 
            // comboBoxPorts
            // 
            comboBoxPorts.FormattingEnabled = true;
            comboBoxPorts.Location = new Point(206, 17);
            comboBoxPorts.Name = "comboBoxPorts";
            comboBoxPorts.Size = new Size(73, 23);
            comboBoxPorts.TabIndex = 7;
            // 
            // textBoxCommand
            // 
            textBoxCommand.Location = new Point(13, 58);
            textBoxCommand.Name = "textBoxCommand";
            textBoxCommand.Size = new Size(100, 23);
            textBoxCommand.TabIndex = 8;
            // 
            // numericUpDownValue
            // 
            numericUpDownValue.Location = new Point(13, 102);
            numericUpDownValue.Name = "numericUpDownValue";
            numericUpDownValue.Size = new Size(120, 23);
            numericUpDownValue.TabIndex = 9;
            // 
            // labelCommand
            // 
            labelCommand.AutoSize = true;
            labelCommand.Location = new Point(13, 40);
            labelCommand.Name = "labelCommand";
            labelCommand.Size = new Size(37, 15);
            labelCommand.TabIndex = 10;
            labelCommand.Text = "Texte:";
            // 
            // labelValue
            // 
            labelValue.AutoSize = true;
            labelValue.Location = new Point(13, 84);
            labelValue.Name = "labelValue";
            labelValue.Size = new Size(42, 15);
            labelValue.TabIndex = 11;
            labelValue.Text = "Valeur:";
            // 
            // buttonSend
            // 
            buttonSend.Location = new Point(13, 131);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(75, 23);
            buttonSend.TabIndex = 12;
            buttonSend.Text = "Envoyer";
            buttonSend.UseVisualStyleBackColor = true;
            buttonSend.Click += buttonSend_Click;
            // 
            // textBoxResponse
            // 
            textBoxResponse.Location = new Point(13, 170);
            textBoxResponse.Multiline = true;
            textBoxResponse.Name = "textBoxResponse";
            textBoxResponse.ReadOnly = true;
            textBoxResponse.ScrollBars = ScrollBars.Vertical;
            textBoxResponse.Size = new Size(196, 168);
            textBoxResponse.TabIndex = 13;
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 18;
            // 
            // buttonCW
            // 
            buttonCW.Location = new Point(38, 356);
            buttonCW.Name = "buttonCW";
            buttonCW.Size = new Size(75, 23);
            buttonCW.TabIndex = 15;
            buttonCW.Text = "Sens +";
            buttonCW.UseVisualStyleBackColor = true;
            buttonCW.Click += buttonCW_Click;
            // 
            // buttonCCW
            // 
            buttonCCW.Location = new Point(119, 356);
            buttonCCW.Name = "buttonCCW";
            buttonCCW.Size = new Size(75, 23);
            buttonCCW.TabIndex = 16;
            buttonCCW.Text = "Sens -";
            buttonCCW.UseVisualStyleBackColor = true;
            buttonCCW.Click += buttonCCW_Click;
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(75, 385);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(75, 23);
            buttonStop.TabIndex = 17;
            buttonStop.Text = "Stop";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(709, 430);
            Controls.Add(buttonStop);
            Controls.Add(buttonCCW);
            Controls.Add(buttonCW);
            Controls.Add(label1);
            Controls.Add(textBoxResponse);
            Controls.Add(buttonSend);
            Controls.Add(labelValue);
            Controls.Add(labelCommand);
            Controls.Add(numericUpDownValue);
            Controls.Add(textBoxCommand);
            Controls.Add(comboBoxPorts);
            Controls.Add(buttonDisconnect);
            Controls.Add(chart1);
            Controls.Add(labelSamples);
            Controls.Add(labelTemperature);
            Controls.Add(labelPort);
            Controls.Add(buttonConnect);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownValue).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonConnect;
        private Label labelPort;
        private Label labelTemperature;
        private Label labelSamples;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Button buttonDisconnect;
        private System.Windows.Forms.Timer reconnectTimer;
        private ComboBox comboBoxPorts;
        private TextBox textBoxCommand;
        private NumericUpDown numericUpDownValue;
        private Label labelCommand;
        private Label labelValue;
        private Button buttonSend;
        private TextBox textBoxResponse;
        private Label label1;
        private Button buttonCW;
        private Button buttonCCW;
        private Button buttonStop;
    }
}
