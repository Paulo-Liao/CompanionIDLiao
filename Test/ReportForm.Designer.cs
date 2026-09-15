namespace CompanionIDLiao
{
    partial class ReportForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportForm));
            reportViewerFront = new Microsoft.Reporting.WinForms.ReportViewer();
            reportViewerBack = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            // 
            // reportViewerFront
            // 
            resources.ApplyResources(reportViewerFront, "reportViewerFront");
            reportViewerFront.Name = "ReportViewer";
            reportViewerFront.ServerReport.BearerToken = null;
            reportViewerFront.PrintingBegin += reportViewerFront_PrintingBegin;
            // 
            // reportViewerBack
            // 
            resources.ApplyResources(reportViewerBack, "reportViewerBack");
            reportViewerBack.Name = "ReportViewer";
            reportViewerBack.ServerReport.BearerToken = null;
            // 
            // ReportForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Name = "ReportForm";
            Load += Form3_Load;
            ResumeLayout(false);
        }

        #endregion
        private Microsoft.Reporting.WinForms.ReportViewer reportViewerFront;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewerBack;
    }
}