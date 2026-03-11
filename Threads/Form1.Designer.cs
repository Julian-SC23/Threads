namespace Threads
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
            PCBrojo = new PictureBox();
            BTNiniciar = new Button();
            PCBverde = new PictureBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)PCBrojo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PCBverde).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // PCBrojo
            // 
            PCBrojo.BorderStyle = BorderStyle.Fixed3D;
            PCBrojo.Location = new Point(47, 33);
            PCBrojo.Name = "PCBrojo";
            PCBrojo.Size = new Size(283, 263);
            PCBrojo.TabIndex = 0;
            PCBrojo.TabStop = false;
            // 
            // BTNiniciar
            // 
            BTNiniciar.Location = new Point(488, 387);
            BTNiniciar.Name = "BTNiniciar";
            BTNiniciar.Size = new Size(112, 34);
            BTNiniciar.TabIndex = 3;
            BTNiniciar.Text = "Iniciar";
            BTNiniciar.UseVisualStyleBackColor = true;
            BTNiniciar.Click += BTNiniciar_Click;
            // 
            // PCBverde
            // 
            PCBverde.BorderStyle = BorderStyle.Fixed3D;
            PCBverde.Location = new Point(377, 33);
            PCBverde.Name = "PCBverde";
            PCBverde.Size = new Size(282, 263);
            PCBverde.TabIndex = 4;
            PCBverde.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Location = new Point(710, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(282, 263);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1062, 520);
            Controls.Add(pictureBox1);
            Controls.Add(PCBverde);
            Controls.Add(BTNiniciar);
            Controls.Add(PCBrojo);
            Name = "Form1";
            Text = "Threads";
            ((System.ComponentModel.ISupportInitialize)PCBrojo).EndInit();
            ((System.ComponentModel.ISupportInitialize)PCBverde).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox PCBrojo;
        private Button BTNiniciar;
        private PictureBox PCBverde;
        private PictureBox pictureBox1;
    }
}
