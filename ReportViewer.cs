#region Using

using  System;
using  System.Collections.Generic;
using  System.ComponentModel;
using  System.Data;
using  System.Drawing;
using  System.Text;

using Microsoft.Reporting.WebForms;
using  Gizmox.WebGUI.Common;
using  Gizmox.WebGUI.Forms;

using  System.IO;
using  System.Web;
using  Gizmox.WebGUI.Common.Interfaces;
using  Gizmox.WebGUI.Common.Gateways;
using  Gizmox.WebGUI.Common.Resources;
#endregion

namespace Reporting
{
    public partial class ReportViewer : UserControl
    {
        public enum RenderType { MSReportViewer, PDFReportViewer, }
        public enum ReportType { PDF, EXCEL, WORD, IMAGE } //pdf doc, xls, tif
        private Timer _RenderDelay = new Timer();
        private string _ReportName, _ReportFile, _ReportPath, _MimeType = "";
        private byte[] _Stream;
        private ReportType _type;

        private PDFReportViewer PDFREPORT;
        //private MSReportViewer MSREPORT;
        private ReportDataSource[] _DS;

        public ReportViewer()
        {
            InitializeComponent();
            _RenderDelay.Tick += new EventHandler(PreviewRender);
            _RenderDelay.Interval = 100;
        }

        public void Clear()
        {
            this.Controls.Clear();
        }

        public void Render(RenderType Type, string ReportPath, string ReportFile, string ReportName, ReportDataSource[] Data)
        {
            _ReportName = ReportName;
            _ReportPath = ReportPath;
            _ReportFile = ReportFile;
            _DS = Data;
            switch (Type)
            {
                case RenderType.MSReportViewer:
                    //GenerateMSReport();
                    break;
                case RenderType.PDFReportViewer:
                    GeneratePDFReport("Report is being generated<br>please wait...");
                    break;
            }
        }

        public byte[] FileRender(ReportType Type, string ReportPath, string ReportFile, string ReportName, ReportDataSource[] Data)
        {
            return FileRender(Type.ToString(), ReportPath, ReportFile, ReportName, Data);
        }

        public byte[] FileRender(string Type, string ReportPath, string ReportFile, string ReportName, ReportDataSource[] Data)
        {
            _ReportName = ReportName;
            _ReportPath = ReportPath;
            _ReportFile = ReportFile;
            _DS = Data;
            
            Microsoft.Reporting.WebForms.Warning[] warnings;
            Microsoft.Reporting.WebForms.LocalReport DirectReport = new LocalReport();
            DirectReport.ReportPath = this.Context.Server.MapPath(_ReportPath + _ReportFile);
            for (int dsIndex = 0; dsIndex < _DS.Length; dsIndex++)
            {
                DirectReport.DataSources.Add(_DS[dsIndex]);
            }

            string[] streamids;
            string encoding, extension;

            return DirectReport.Render(Type, null, out _MimeType, out encoding, out extension, out streamids, out warnings);

        }

        private void PreviewRender(object sender, EventArgs e)
        {
            //Microsoft.Reporting.WebForms.LocalReport DirectReport = new LocalReport();
            //DirectReport.ReportPath = this.Context.Server.MapPath(_ReportPath + _ReportFile);
            //DirectReport.DataSources.Add(_DS);
            //Microsoft.Reporting.WebForms.Warning[] warnings;

            //string[] streamids;
            //string encoding, extension;

            //_Stream = DirectReport.Render("PDF", null, out _MimeType, out encoding, out extension, out streamids, out warnings);
            
            PDFREPORT.LocalReport( _ReportName, _MimeType, _Stream);
            _RenderDelay.Stop();
        }

        //private void GeneratePDFReport(string LoadingMSG)
        //{
        //    PDFREPORT = new PDFReportViewer();

        //    this.Controls.Clear();
        //    this.Controls.Add(PDFREPORT);

        //    PDFREPORT.Html = "<table width='100%' height='100%'><tr><td valign='middle'><font size='2' color='#000000' face='Tahoma'><center><b>" + LoadingMSG;
        //    PDFREPORT.Dock = DockStyle.Fill;
        //    _RenderDelay.Start();
        //}

        private void GeneratePDFReport(string LoadingMSG)
        {
            string[] streamids;
            string encoding, extension;
            Microsoft.Reporting.WebForms.LocalReport DirectReport = new LocalReport();
            DirectReport.ReportPath = this.Context.Server.MapPath(_ReportPath + _ReportFile);

            for (int dsIndex = 0; dsIndex < _DS.Length; dsIndex++)
            {
                DirectReport.DataSources.Add(_DS[dsIndex]);
            }

            Microsoft.Reporting.WebForms.Warning[] warnings;
            _Stream = DirectReport.Render("PDF", null, out _MimeType, out encoding, out extension, out streamids, out warnings);

            PDFREPORT = new PDFReportViewer(_ReportName, _MimeType, _Stream);

            this.Controls.Clear();
            this.Controls.Add(PDFREPORT);

            PDFREPORT.Html = "<table width='100%' height='100%'><tr><td valign='middle'><font size='2' color='#000000' face='Tahoma'><center><b>" + LoadingMSG;
            PDFREPORT.Dock = DockStyle.Fill;
            _RenderDelay.Start();
        }

        //private void GenerateMSReport()
        //{
        //    MSREPORT = new MSReportViewer();

        //    this.Controls.Clear();
        //    this.Controls.Add(MSREPORT); //Add before generating report!

        //    string ctrlcode = "<%@ Control Language=\"C#\" %>";
        //    ctrlcode += "<%@ Register TagPrefix=\"ctrl\" Assembly=\"Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a\" Namespace=\"Microsoft.Reporting.WebForms\" %>";
        //    ctrlcode += "<%@ Register tagPrefix=\"asp\" Namespace=\"System.Web.UI\" Assembly=\"System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31BF3856AD364E35\" %>";
        //    ctrlcode += "<asp:ScriptManager ID=\"ScriptManager1\" runat=\"server\" />";
        //    ctrlcode += "<ctrl:ReportViewer ID=\"hosted_control_id\" runat=\"server\" />";

        //    MSREPORT.Dock = DockStyle.Fill;
        //    MSREPORT.ControlCode = ctrlcode;
        //    MSREPORT.ControlID = "hosted_control_id";
        //    MSREPORT.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
        //    MSREPORT.LocalReport.ReportPath = this.Context.Server.MapPath(_ReportPath + _ReportFile);
            
        //    for (int dsIndex = 0; dsIndex < _DS.Length; dsIndex++)
        //    {
        //        MSREPORT.LocalReport.DataSources.Add(_DS[dsIndex]);
        //    }
        //}

    }
}