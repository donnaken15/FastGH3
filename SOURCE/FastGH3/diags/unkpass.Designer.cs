partial class unkpass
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
			this.hint = new System.Windows.Forms.Label();
			this.ok = new System.Windows.Forms.Button();
			this.text = new System.Windows.Forms.TextBox();
			this.shp = new System.Windows.Forms.CheckBox();
			this.SuspendLayout();
			// 
			// hint
			// 
			this.hint.Dock = System.Windows.Forms.DockStyle.Fill;
			this.hint.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.hint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.hint.Location = new System.Drawing.Point(0, 0);
			this.hint.Name = "hint";
			this.hint.Size = new System.Drawing.Size(392, 82);
			this.hint.TabIndex = 0;
			this.hint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// ok
			// 
			this.ok.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.ok.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.ok.FlatStyle = System.Windows.Forms.FlatStyle.System;
			this.ok.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.ok.Location = new System.Drawing.Point(327, 20);
			this.ok.Name = "ok";
			this.ok.Size = new System.Drawing.Size(61, 26);
			this.ok.TabIndex = 3;
			this.ok.Text = "OK";
			this.ok.UseVisualStyleBackColor = true;
			// 
			// text
			// 
			this.text.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.text.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
			this.text.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.text.Location = new System.Drawing.Point(21, 20);
			this.text.Name = "text";
			this.text.Size = new System.Drawing.Size(300, 26);
			this.text.TabIndex = 4;
			this.text.UseSystemPasswordChar = true;
			this.text.KeyDown += new System.Windows.Forms.KeyEventHandler(this.enter);
			// 
			// shp
			// 
			this.shp.AutoSize = true;
			this.shp.Location = new System.Drawing.Point(4, 26);
			this.shp.Name = "shp";
			this.shp.Size = new System.Drawing.Size(15, 14);
			this.shp.TabIndex = 5;
			this.shp.UseVisualStyleBackColor = true;
			this.shp.CheckedChanged += new System.EventHandler(this.spt);
			// 
			// unkpass
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(392, 82);
			this.Controls.Add(this.shp);
			this.Controls.Add(this.text);
			this.Controls.Add(this.ok);
			this.Controls.Add(this.hint);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.Name = "unkpass";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Information";
			this.ResumeLayout(false);
			this.PerformLayout();

	}

	#endregion

	private System.Windows.Forms.Label hint;
	private System.Windows.Forms.Button ok;
	private System.Windows.Forms.TextBox text;
	private System.Windows.Forms.CheckBox shp;
}
