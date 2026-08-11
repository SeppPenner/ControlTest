namespace ControlTest
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.led1 = new ControlTest.Led();
            this.led2 = new ControlTest.Led();
            this.SuspendLayout();
            //
            // led1
            //
            this.led1.BooleanState = true;
            this.led1.Caption = "";
            this.led1.CaptionPosition = ControlTest.ECaptionPosition.Left;
            this.led1.LedColor = ControlTest.EColor.Yellow;
            this.led1.Location = new System.Drawing.Point(113, 96);
            this.led1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.led1.Name = "led1";
            this.led1.Shape = ControlTest.EShape.Circle;
            this.led1.Size = new System.Drawing.Size(58, 53);
            this.led1.State = ControlTest.EState.StateOn;
            this.led1.TabIndex = 0;
            //
            // led2
            //
            this.led2.BooleanState = true;
            this.led2.Caption = "Connected";
            this.led2.CaptionPosition = ControlTest.ECaptionPosition.Right;
            this.led2.LedColor = ControlTest.EColor.Green;
            this.led2.Location = new System.Drawing.Point(113, 156);
            this.led2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.led2.Name = "led2";
            this.led2.Shape = ControlTest.EShape.Circle;
            this.led2.Size = new System.Drawing.Size(204, 59);
            this.led2.State = ControlTest.EState.StateOn;
            this.led2.TabIndex = 1;
            //
            // Main
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(331, 302);
            this.Controls.Add(this.led2);
            this.Controls.Add(this.led1);
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Main";
            this.Text = "ControlTest";
            this.ResumeLayout(false);

        }

        #endregion

        private Led led1;
        private Led led2;
    }
}
