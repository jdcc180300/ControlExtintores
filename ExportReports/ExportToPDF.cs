using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using iTextSharp.text.pdf.collection;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using System.Globalization;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using System.Web.UI.WebControls;
using NPOI.HSSF.Record.Formula.Functions;
using System.Security.Cryptography;

namespace ControlExtintores.ExportReports
{
    public class ExportToPDF
    {
        public static void GenerateAreaRevision(string pathFile, DataTable dt, string yearTrack, string monthvalue, string dayValue, string nombreAv)
        {
            string TitleHead1 = "MONTY INDUSTRIES, S.A. DE C.V.";
            string Subtitle1 = "FORMATO DE REVISIÓN MENSUAL DE EXTINTORES";
            string Fullpath = pathFile + ".pdf";
            
            DateTime fecha = new DateTime(int.Parse(yearTrack),int.Parse(monthvalue),int.Parse(dayValue));
            string fechaprint = fecha.ToString("dd/MM/yyyy");
            //MessageBox.Show("Crear el Doc");
            using (FileStream HeadCount = new FileStream(Fullpath, FileMode.Create))
            {
                using (Document HCDoc = new Document(PageSize.LETTER.Rotate(), 25.0f, 25.0f, 25.0f, 10.0f))
                {
                    PdfWriter writer = PdfWriter.GetInstance(HCDoc, HeadCount);
                    HCDoc.Open();
                    //Registrar fuentes de formato
                    string Winding2 = "Winding2", Winding = "Winding", arialCB = "Arial Cursive Bold", arial = "Arial";
                    string temp1 = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory)) + "\\Fuentes";
                    string Winding2Path = Path.Combine(temp1, "WINGDNG2.TTF");
                    string WindingPath = Path.Combine(temp1, "wingding.ttf");
                    string arialPath = Path.Combine(temp1, "arial.ttf");
                    FontFactory.Register(arialPath, arial);
                    FontFactory.Register(WindingPath, Winding);
                    FontFactory.Register(Winding2Path, Winding2);
                    //Crear fuentes
                    iTextSharp.text.Font Arial10 = FontFactory.GetFont(arial, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial9 = FontFactory.GetFont(arial, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Winding29 = FontFactory.GetFont(Winding2, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Winding9 = FontFactory.GetFont(Winding, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    //Columnas con espacios en blanco
                    PdfPCell space1 = new PdfPCell(); //1 Column Title blank
                    space1.BorderWidth = 0.0f;
                    space1.Colspan = 1;
                    PdfPCell space2 = new PdfPCell(); //2 Column Title blank
                    space2.BorderWidth = 0.0f;
                    space2.Colspan = 2;
                    PdfPCell space3 = new PdfPCell(); //3 Column Title blank
                    space3.BorderWidth = 0.0f;
                    space3.MinimumHeight = 2;
                    space3.Colspan = 3;
                    PdfPCell space4 = new PdfPCell(); //4 Column Title blank
                    space4.BorderWidth = 0.0f;
                    space4.Colspan = 4;
                    PdfPCell space13 = new PdfPCell(); //13 Column Title blank
                    space13.BorderWidth = 0.0f;
                    space13.MinimumHeight = 10;
                    space13.Colspan = 13;
                    PdfPCell space12 = new PdfPCell(); //12 Column Title blank
                    space12.BorderWidth = 0.0f;
                    space12.MinimumHeight = 10;
                    space12.Colspan = 12;

                    //Generar documento
                    PdfPTable TbRev = new PdfPTable(13);
                    TbRev.WidthPercentage = 100;
                    TbRev.SetWidths(new float[] { 0.8f, 0.8f, 1.0f, 1.0f, 0.9f, 1.3f, 1.0f, 1.0f, 1.0f, 0.9f, 1.3f, 1.0f, 1.0f });
                    TbRev.HorizontalAlignment = Element.ALIGN_LEFT;
                    TbRev.HeaderRows = 7;
                    //Titulos de documento
                    PdfPCell TitleR = new PdfPCell(new Phrase(TitleHead1, Arial10));
                    TitleR.BorderWidth = 0.0f;
                    TitleR.HorizontalAlignment = Element.ALIGN_CENTER;
                    TitleR.Colspan = 13;
                    TbRev.AddCell(TitleR);
                    PdfPCell SubtitleR = new PdfPCell(new Phrase(Subtitle1, Arial10));
                    SubtitleR.BorderWidth = 0.0f;
                    SubtitleR.HorizontalAlignment = Element.ALIGN_CENTER;
                    SubtitleR.Colspan = 13;
                    TbRev.AddCell(SubtitleR);
                    TbRev.AddCell(space13);
                    PdfPCell CellNAV = new PdfPCell(new Phrase("ÁREA:", Arial10));
                    CellNAV.BorderWidth = 0.0f;
                    CellNAV.HorizontalAlignment = Element.ALIGN_RIGHT;
                    CellNAV.VerticalAlignment = Element.ALIGN_BOTTOM;
                    CellNAV.Colspan = 1;
                    TbRev.AddCell(CellNAV);
                    PdfPCell CellNAVB = new PdfPCell(new Phrase(nombreAv, Arial10));
                    CellNAVB.BorderWidth = 0.0f;
                    CellNAVB.BorderWidthBottom = 0.5f;
                    CellNAVB.HorizontalAlignment = Element.ALIGN_CENTER;
                    CellNAVB.VerticalAlignment = Element.ALIGN_BOTTOM;
                    CellNAVB.Colspan = 2;
                    TbRev.AddCell(CellNAVB);
                    TbRev.AddCell(space1);
                    PdfPCell CellF = new PdfPCell(new Phrase("FECHA:", Arial10));
                    CellF.BorderWidth = 0.0f;
                    CellF.HorizontalAlignment = Element.ALIGN_RIGHT;
                    CellF.VerticalAlignment = Element.ALIGN_BOTTOM;
                    CellF.Colspan = 1;
                    TbRev.AddCell(CellF);
                    PdfPCell CellFB = new PdfPCell(new Phrase(fechaprint, Arial10));
                    CellFB.BorderWidth = 0.0f;
                    CellFB.BorderWidthBottom = 0.5f;
                    CellFB.HorizontalAlignment = Element.ALIGN_CENTER;
                    CellFB.VerticalAlignment = Element.ALIGN_BOTTOM;
                    CellFB.Colspan = 2;
                    TbRev.AddCell(CellFB);
                    //TbRev.AddCell(space1);
                    PdfPCell CellPQRLR = new PdfPCell(new Phrase("PERSONA QUE REALIZA LA REVISIÓN:", Arial10));
                    CellPQRLR.BorderWidth = 0.0f;
                    CellPQRLR.HorizontalAlignment = Element.ALIGN_RIGHT;
                    CellPQRLR.VerticalAlignment = Element.ALIGN_BOTTOM;
                    CellPQRLR.Colspan = 4;
                    TbRev.AddCell(CellPQRLR);
                    PdfPCell CellPQRLRB = new PdfPCell(new Phrase("", Arial10));
                    CellPQRLRB.BorderWidth = 0.0f;
                    CellPQRLRB.BorderWidthBottom = 0.5f;
                    CellPQRLRB.HorizontalAlignment = Element.ALIGN_CENTER;
                    CellPQRLRB.Colspan = 2;
                    TbRev.AddCell(CellPQRLRB);
                    PdfPCell CellNFB = new PdfPCell(new Phrase("", Arial10));
                    CellNFB.BorderWidth = 0.0f;
                    CellNFB.HorizontalAlignment = Element.ALIGN_CENTER;
                    CellNFB.Colspan = 11;
                    TbRev.AddCell(CellNFB);
                    PdfPCell CellNF = new PdfPCell(new Phrase("NOMBRE Y FIRMA", Arial10));
                    CellNF.BorderWidth = 0.0f;
                    CellNF.HorizontalAlignment = Element.ALIGN_CENTER;
                    CellNF.Colspan = 2;
                    TbRev.AddCell(CellNF);
                    //Parte de la info de la tabla:
                    TbRev.AddCell(space1);
                    PdfPCell Cell0_0 = new PdfPCell(new Phrase("CRITERIO DE REVISIÓN", Arial10));
                    Cell0_0.BorderWidth = 0.0f;
                    Cell0_0.BorderWidthTop= 0.5f;
                    Cell0_0.BorderWidthLeft = 0.5f;
                    Cell0_0.BorderWidthRight = 0.5f;
                    Cell0_0.HorizontalAlignment = Element.ALIGN_CENTER;
                    Cell0_0.Colspan = 12;
                    TbRev.AddCell(Cell0_0);
                    //Headers tabla
                    string[] headersCells = { "Num.Ext", "Ubicación", "Señalización (área)", "Señales correctas (equipo)", "Capacidad (Kg)", "Próxima fecha de mantenimiento", "Tipo", "Seguro y pasador", "Condiciones físicas", "Etiqueta", "Collarín (para extintores PQS)", "Resultado de revisión", "Anomalías detectadas" };

                    foreach (string header in headersCells)
                    {
                        PdfPCell HeaderCell = new PdfPCell(new Phrase(header, Arial9));
                        HeaderCell.BorderWidth = 0.5f;
                        HeaderCell.HorizontalAlignment = Element.ALIGN_CENTER;
                        HeaderCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        TbRev.AddCell(HeaderCell);
                    }
                    string[] colNames = { "NumExt", "Ubicacion", "SenArea", "SenEquipo", "CapacidadKg", "DueDate", "TipoExt", "SegPasador", "CondFisica", "Etiqueta", "Collarrin", "ResultRev", "Anomalia" };
                    int suma = 0, reinicio= 0;
                    foreach (DataRow row in dt.Rows)
                    {

                        foreach (string col in colNames)
                        {
                            string val = row[col].ToString();
                            //MessageBox.Show(val);
                            double numVal = 0;
                            string colVal = "";
                            Phrase _phrase;
                            if (col == "DueDate") { if (!string.IsNullOrEmpty(val)) { colVal = row.Field<DateTime>(col).ToString("MMM-yy"); } else { colVal = "-";} }
                            else if (col == "CapacidadKg")
                            {
                                if (row["TipoExt"].ToString().ToUpper() == "PQS")
                                {
                                    numVal = double.Parse(val); colVal = numVal.ToString("N0") + " KG";
                                }
                                else
                                {
                                    numVal = double.Parse(val); colVal = numVal.ToString("N1") + " KG";
                                }
                            }
                            else 
                            {
                                colVal = val.ToString();
                            }

                            if (row[col].ToString().ToUpper() == "1" && col != "NumExt")
                            {
                                colVal = "P";
                                _phrase = new Phrase(colVal, Winding29);
                            }
                            else if(row[col].ToString().ToUpper() == "0" && col != "NumExt")
                            {
                                colVal = "O";
                                _phrase = new Phrase(colVal, Winding29);
                            }
                            else if (row[col].ToString().ToUpper() == "2" && col != "NumExt")
                            {
                                colVal = "Prestamo";
                                _phrase = new Phrase(colVal, Arial9);
                            }
                            else { _phrase = new Phrase(colVal, Arial9); }
                            PdfPCell ValCell = new PdfPCell(_phrase); //(new Phrase(colVal, _NormalFontBold));

                            ValCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            ValCell.VerticalAlignment = Element.ALIGN_MIDDLE;

                            TbRev.AddCell(ValCell);
                        }
                        suma = suma + 1;
                        
                        if (suma > 26)
                        {

                            TbRev.AddCell(space13);
                            PdfPCell CellS = new PdfPCell(new Phrase("SEGUIMIENTO A LAS ANOMALIAS:", Arial10));
                            CellS.BorderColor = BaseColor.BLACK;
                            CellS.HorizontalAlignment = Element.ALIGN_RIGHT;
                            CellS.VerticalAlignment = Element.ALIGN_MIDDLE;
                            CellS.BorderWidth = 0.0f;
                            CellS.Colspan = 4;
                            TbRev.AddCell(CellS);
                            PdfPCell CellSB = new PdfPCell(new Phrase("", Arial10));
                            CellSB.BorderColor = BaseColor.BLACK;
                            CellSB.HorizontalAlignment = Element.ALIGN_CENTER;
                            CellSB.VerticalAlignment = Element.ALIGN_MIDDLE;
                            CellSB.BorderWidth = 0.0f;
                            CellSB.BorderWidthBottom = 0.5f;
                            CellSB.Colspan = 9;
                            TbRev.AddCell(CellSB);
                            PdfPCell CellSB2 = new PdfPCell(new Phrase("", Arial9));
                            CellSB2.BorderColor = BaseColor.BLACK;
                            CellSB2.HorizontalAlignment = Element.ALIGN_CENTER;
                            CellSB2.VerticalAlignment = Element.ALIGN_MIDDLE;
                            CellSB2.MinimumHeight = 15;
                            CellSB2.BorderWidth = 0.0f;
                            CellSB2.BorderWidthBottom = 0.5f;
                            CellSB2.Colspan = 13;
                            TbRev.AddCell(CellSB2);
                            TbRev.AddCell(CellSB2);
                            TbRev.AddCell(CellSB2);
                            TbRev.AddCell(CellSB2);
                            suma = 0;
                            reinicio = reinicio + 1;
                        }
                    }


                    //Agregar Nota de seguimiento

                    if (reinicio >= 0)
                    {
                        TbRev.AddCell(space13);

                        PdfPCell CellS = new PdfPCell(new Phrase("SEGUIMIENTO A LAS ANOMALIAS:", Arial10));
                        CellS.BorderColor = BaseColor.BLACK;
                        CellS.HorizontalAlignment = Element.ALIGN_RIGHT;
                        CellS.VerticalAlignment = Element.ALIGN_MIDDLE;
                        CellS.BorderWidth = 0.0f;
                        CellS.Colspan = 4;
                        TbRev.AddCell(CellS);
                        PdfPCell CellSB = new PdfPCell(new Phrase("", Arial10));
                        CellSB.BorderColor = BaseColor.BLACK;
                        CellSB.HorizontalAlignment = Element.ALIGN_CENTER;
                        CellSB.VerticalAlignment = Element.ALIGN_MIDDLE;
                        CellSB.BorderWidth = 0.0f;
                        CellSB.BorderWidthBottom = 0.5f;
                        CellSB.Colspan = 9;
                        TbRev.AddCell(CellSB);
                        PdfPCell CellSB2 = new PdfPCell(new Phrase("", Arial9));
                        CellSB2.BorderColor = BaseColor.BLACK;
                        CellSB2.HorizontalAlignment = Element.ALIGN_CENTER;
                        CellSB2.VerticalAlignment = Element.ALIGN_MIDDLE;
                        CellSB2.MinimumHeight = 15;
                        CellSB2.BorderWidth = 0.0f;
                        CellSB2.BorderWidthBottom = 0.5f;
                        CellSB2.Colspan = 13;
                        TbRev.AddCell(CellSB2);
                        TbRev.AddCell(CellSB2);
                        TbRev.AddCell(CellSB2);
                        TbRev.AddCell(CellSB2);
                        TbRev.AddCell(space13);
                    }

                    HCDoc.Add(TbRev);
                    //Cerrar documento
                    HCDoc.Close();
                    writer.Close();
                }
            }
        }

        public static void GenerateCompRevision(string pathFile, DataTable dt, DataTable dt2, string yearTrack, string monthvalue, string dayValue, string compId)
        {
            
            string Fullpath = pathFile + ".pdf";

            DateTime fecha = new DateTime(int.Parse(yearTrack), int.Parse(monthvalue), int.Parse(dayValue));
            string fechaprint = fecha.ToString("dd/MM/yyyy");
            //MessageBox.Show("Crear el Doc");
            using (FileStream HeadCount = new FileStream(Fullpath, FileMode.Create))
            {
                using (Document HCDoc = new Document(PageSize.LETTER.Rotate(), 25.0f, 25.0f, 50.0f, 125.0f))
                {
                    PdfWriter writer = PdfWriter.GetInstance(HCDoc, HeadCount);

                    writer.PageEvent = new ITextEvents(compId);
                    HCDoc.Open();
                    //Registrar fuentes de formato
                    string Winding2 = "Winding2", Winding = "Winding", arialCB = "Arial Cursive Bold", arial = "Arial";
                    string temp1 = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory)) + "\\Fuentes";
                    string Winding2Path = Path.Combine(temp1, "WINGDNG2.TTF");
                    string WindingPath = Path.Combine(temp1, "wingding.ttf");
                    string arialPath = Path.Combine(temp1, "arial.ttf");
                    FontFactory.Register(arialPath, arial);
                    FontFactory.Register(WindingPath, Winding);
                    FontFactory.Register(Winding2Path, Winding2);
                    //Crear fuentes
                    iTextSharp.text.Font Arial10 = FontFactory.GetFont(arial, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial9 = FontFactory.GetFont(arial, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Winding29 = FontFactory.GetFont(Winding2, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Winding9 = FontFactory.GetFont(Winding, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    //Columnas con espacios en blanco
                    PdfPCell space1 = new PdfPCell(); //1 Column Title blank
                    space1.BorderWidth = 0.0f;
                    space1.Colspan = 1;
                    PdfPCell space2 = new PdfPCell(); //2 Column Title blank
                    space2.BorderWidth = 0.0f;
                    space2.Colspan = 2;
                    PdfPCell space3 = new PdfPCell(); //3 Column Title blank
                    space3.BorderWidth = 0.0f;
                    space3.MinimumHeight = 2;
                    space3.Colspan = 3;
                    PdfPCell space4 = new PdfPCell(); //4 Column Title blank
                    space4.BorderWidth = 0.0f;
                    space4.Colspan = 4;
                    PdfPCell space13 = new PdfPCell(); //13 Column Title blank
                    space13.BorderWidth = 0.0f;
                    space13.MinimumHeight = 10;
                    space13.Colspan = 13;
                    PdfPCell space12 = new PdfPCell(); //12 Column Title blank
                    space12.BorderWidth = 0.0f;
                    space12.MinimumHeight = 10;
                    space12.Colspan = 12;

                    //Generar documento
                    foreach(DataRow arearow in dt2.Rows)
                    {
                        string NombreAv = arearow["NombreAV"].ToString();
                        string AvClasif = arearow["AreaVehId_FK"].ToString();
                        PdfPTable TbRev = new PdfPTable(13);
                        TbRev.WidthPercentage = 100;
                        TbRev.SetWidths(new float[] { 0.8f, 0.8f, 1.0f, 1.0f, 0.9f, 1.3f, 1.0f, 1.0f, 1.0f, 0.9f, 1.3f, 1.0f, 1.0f });
                        TbRev.HorizontalAlignment = Element.ALIGN_LEFT;
                        TbRev.HeaderRows = 5;
                        //Titulos de documento

                        TbRev.AddCell(space13);
                        PdfPCell CellNAV = new PdfPCell(new Phrase("ÁREA:", Arial10));
                        CellNAV.BorderWidth = 0.0f;
                        CellNAV.HorizontalAlignment = Element.ALIGN_RIGHT;
                        CellNAV.VerticalAlignment = Element.ALIGN_BOTTOM;
                        CellNAV.Colspan = 1;
                        TbRev.AddCell(CellNAV);
                        PdfPCell CellNAVB = new PdfPCell(new Phrase(NombreAv, Arial10));
                        CellNAVB.BorderWidth = 0.0f;
                        CellNAVB.BorderWidthBottom = 0.5f;
                        CellNAVB.HorizontalAlignment = Element.ALIGN_CENTER;
                        CellNAVB.VerticalAlignment = Element.ALIGN_BOTTOM;
                        CellNAVB.Colspan = 2;
                        TbRev.AddCell(CellNAVB);
                        TbRev.AddCell(space1);
                        PdfPCell CellF = new PdfPCell(new Phrase("FECHA:", Arial10));
                        CellF.BorderWidth = 0.0f;
                        CellF.HorizontalAlignment = Element.ALIGN_RIGHT;
                        CellF.VerticalAlignment = Element.ALIGN_BOTTOM;
                        CellF.Colspan = 1;
                        TbRev.AddCell(CellF);
                        PdfPCell CellFB = new PdfPCell(new Phrase(fechaprint, Arial10));
                        CellFB.BorderWidth = 0.0f;
                        CellFB.BorderWidthBottom = 0.5f;
                        CellFB.HorizontalAlignment = Element.ALIGN_CENTER;
                        CellFB.VerticalAlignment = Element.ALIGN_BOTTOM;
                        CellFB.Colspan = 2;
                        TbRev.AddCell(CellFB);
                        //TbRev.AddCell(space1);
                        PdfPCell CellPQRLR = new PdfPCell(new Phrase("PERSONA QUE REALIZA LA REVISIÓN:", Arial10));
                        CellPQRLR.BorderWidth = 0.0f;
                        CellPQRLR.HorizontalAlignment = Element.ALIGN_RIGHT;
                        CellPQRLR.VerticalAlignment = Element.ALIGN_BOTTOM;
                        CellPQRLR.Colspan = 4;
                        TbRev.AddCell(CellPQRLR);
                        PdfPCell CellPQRLRB = new PdfPCell(new Phrase("", Arial10));
                        CellPQRLRB.BorderWidth = 0.0f;
                        CellPQRLRB.BorderWidthBottom = 0.5f;
                        CellPQRLRB.HorizontalAlignment = Element.ALIGN_CENTER;
                        CellPQRLRB.Colspan = 2;
                        TbRev.AddCell(CellPQRLRB);
                        PdfPCell CellNFB = new PdfPCell(new Phrase("", Arial10));
                        CellNFB.BorderWidth = 0.0f;
                        CellNFB.HorizontalAlignment = Element.ALIGN_CENTER;
                        CellNFB.Colspan = 11;
                        TbRev.AddCell(CellNFB);
                        PdfPCell CellNF = new PdfPCell(new Phrase("NOMBRE Y FIRMA", Arial10));
                        CellNF.BorderWidth = 0.0f;
                        CellNF.HorizontalAlignment = Element.ALIGN_CENTER;
                        CellNF.Colspan = 2;
                        TbRev.AddCell(CellNF);
                        //Parte de la info de la tabla:
                        TbRev.AddCell(space1);
                        PdfPCell Cell0_0 = new PdfPCell(new Phrase("CRITERIO DE REVISIÓN", Arial10));
                        Cell0_0.BorderWidth = 0.0f;
                        Cell0_0.BorderWidthTop = 0.5f;
                        Cell0_0.BorderWidthLeft = 0.5f;
                        Cell0_0.BorderWidthRight = 0.5f;
                        Cell0_0.HorizontalAlignment = Element.ALIGN_CENTER;
                        Cell0_0.Colspan = 12;
                        TbRev.AddCell(Cell0_0);
                        //Headers tabla
                        string[] headersCells = { "Num.Ext", "Ubicación", "Señalización (área)", "Señales correctas (equipo)", "Capacidad (Kg)", "Próxima fecha de mantenimiento", "Tipo", "Seguro y pasador", "Condiciones físicas", "Etiqueta", "Collarín (para extintores PQS)", "Resultado de revisión", "Anomalías detectadas" };

                        foreach (string header in headersCells)
                        {
                            PdfPCell HeaderCell = new PdfPCell(new Phrase(header, Arial9));
                            HeaderCell.BorderWidth = 0.5f;
                            HeaderCell.HorizontalAlignment = Element.ALIGN_CENTER;
                            HeaderCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                            TbRev.AddCell(HeaderCell);
                        }
                        string[] colNames = { "NumExt", "Ubicacion", "SenArea", "SenEquipo", "CapacidadKg", "DueDate", "TipoExt", "SegPasador", "CondFisica", "Etiqueta", "Collarrin", "ResultRev", "Anomalia" };
                        int suma = 0, reinicio = 0;
                        foreach (DataRow row in dt.Rows)
                        {
                            string areaVehInd = row["AreaVehId_FK"].ToString();
                            if(AvClasif == areaVehInd)
                            {
                                foreach (string col in colNames)
                                {
                                    string val = row[col].ToString();
                                    //MessageBox.Show(val);
                                    double numVal = 0;
                                    string colVal = "";
                                    Phrase _phrase;
                                    if (col == "DueDate") { if (!string.IsNullOrEmpty(val)) { colVal = row.Field<DateTime>(col).ToString("MMM-yy"); } else { colVal = "-"; } }
                                    else if (col == "CapacidadKg")
                                    {
                                        if (row["TipoExt"].ToString().ToUpper() == "PQS")
                                        {
                                            numVal = double.Parse(val); colVal = numVal.ToString("N0") + " KG";
                                        }
                                        else
                                        {
                                            numVal = double.Parse(val); colVal = numVal.ToString("N1") + " KG";
                                        }
                                    }
                                    else
                                    {
                                        colVal = val.ToString();
                                    }


                                    if (row[col].ToString().ToUpper() == "1" && col != "NumExt")
                                    {
                                        colVal = "P";
                                        _phrase = new Phrase(colVal, Winding29);
                                    }
                                    else if (row[col].ToString().ToUpper() == "0" && col != "NumExt")
                                    {
                                        colVal = "O";
                                        _phrase = new Phrase(colVal, Winding29);
                                    }
                                    else if (row[col].ToString().ToUpper() == "2" && col != "NumExt")
                                    {
                                        colVal = "Prestamo";
                                        _phrase = new Phrase(colVal, Arial9);
                                    }
                                    else { _phrase = new Phrase(colVal, Arial9); }
                                    PdfPCell ValCell = new PdfPCell(_phrase); //(new Phrase(colVal, _NormalFontBold));

                                    ValCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                    ValCell.VerticalAlignment = Element.ALIGN_MIDDLE;

                                    TbRev.AddCell(ValCell);
                                }
                                suma = suma + 1;
                                TbRev.SplitLate = true;
                                /*if (suma > 26)
                                {

                                    TbRev.AddCell(space13);
                                    PdfPCell CellS = new PdfPCell(new Phrase("SEGUIMIENTO A LAS ANOMALIAS:", Arial10));
                                    CellS.BorderColor = BaseColor.BLACK;
                                    CellS.HorizontalAlignment = Element.ALIGN_RIGHT;
                                    CellS.VerticalAlignment = Element.ALIGN_MIDDLE;
                                    CellS.BorderWidth = 0.0f;
                                    CellS.Colspan = 4;
                                    TbRev.AddCell(CellS);
                                    PdfPCell CellSB = new PdfPCell(new Phrase("", Arial10));
                                    CellSB.BorderColor = BaseColor.BLACK;
                                    CellSB.HorizontalAlignment = Element.ALIGN_CENTER;
                                    CellSB.VerticalAlignment = Element.ALIGN_MIDDLE;
                                    CellSB.BorderWidth = 0.0f;
                                    CellSB.BorderWidthBottom = 0.5f;
                                    CellSB.Colspan = 9;
                                    TbRev.AddCell(CellSB);
                                    PdfPCell CellSB2 = new PdfPCell(new Phrase("", Arial9));
                                    CellSB2.BorderColor = BaseColor.BLACK;
                                    CellSB2.HorizontalAlignment = Element.ALIGN_CENTER;
                                    CellSB2.VerticalAlignment = Element.ALIGN_MIDDLE;
                                    CellSB2.MinimumHeight = 15;
                                    CellSB2.BorderWidth = 0.0f;
                                    CellSB2.BorderWidthBottom = 0.5f;
                                    CellSB2.Colspan = 13;
                                    TbRev.AddCell(CellSB2);
                                    TbRev.AddCell(CellSB2);
                                    TbRev.AddCell(CellSB2);
                                    TbRev.AddCell(CellSB2);
                                    suma = 0;
                                    reinicio = reinicio + 1;
                                }*/
                            }
                        }

                        //Agregar Nota de seguimiento

                        /*if (reinicio >= 0)
                        {
                            TbRev.AddCell(space13);

                            PdfPCell CellS = new PdfPCell(new Phrase("SEGUIMIENTO A LAS ANOMALIAS:", Arial10));
                            CellS.BorderColor = BaseColor.BLACK;
                            CellS.HorizontalAlignment = Element.ALIGN_RIGHT;
                            CellS.VerticalAlignment = Element.ALIGN_MIDDLE;
                            CellS.BorderWidth = 0.0f;
                            CellS.Colspan = 4;
                            TbRev.AddCell(CellS);
                            PdfPCell CellSB = new PdfPCell(new Phrase("", Arial10));
                            CellSB.BorderColor = BaseColor.BLACK;
                            CellSB.HorizontalAlignment = Element.ALIGN_CENTER;
                            CellSB.VerticalAlignment = Element.ALIGN_MIDDLE;
                            CellSB.BorderWidth = 0.0f;
                            CellSB.BorderWidthBottom = 0.5f;
                            CellSB.Colspan = 9;
                            TbRev.AddCell(CellSB);
                            PdfPCell CellSB2 = new PdfPCell(new Phrase("", Arial9));
                            CellSB2.BorderColor = BaseColor.BLACK;
                            CellSB2.HorizontalAlignment = Element.ALIGN_CENTER;
                            CellSB2.VerticalAlignment = Element.ALIGN_MIDDLE;
                            CellSB2.MinimumHeight = 15;
                            CellSB2.BorderWidth = 0.0f;
                            CellSB2.BorderWidthBottom = 0.5f;
                            CellSB2.Colspan = 13;
                            TbRev.AddCell(CellSB2);
                            TbRev.AddCell(CellSB2);
                            TbRev.AddCell(CellSB2);
                            TbRev.AddCell(CellSB2);
                            TbRev.AddCell(space13);
                        }*/
                        //TbRev.AddCell(space13);
                        HCDoc.Add(TbRev);
                        
                        
                        
                    }
                    //Cerrar documento
                    HCDoc.Close();
                    writer.Close();
                }
            }
        }

        public static void GenerateQRAreaVeh(string pathFile, DataTable dtpost, string yearTrack, string nombreAV)
        {
            string TitleHead1 = "Código QR " + nombreAV + " "+ yearTrack;
            string Fullpath = pathFile + ".pdf";
            using (FileStream HeadCount = new FileStream(Fullpath, FileMode.Create))
            {
                using (Document HCDoc = new Document(PageSize.LETTER.Rotate(), 25.0f, 25.0f, 25.0f, 10.0f))
                {
                    PdfWriter writer = PdfWriter.GetInstance(HCDoc, HeadCount);
                    HCDoc.Open();
                    //Registrar fuentes de formato
                    string Winding2 = "Winding2", Winding = "Winding", arialB = "Arial Bold", arial = "Arial";
                    string temp1 = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory)) + "\\Fuentes";
                    string Winding2Path = Path.Combine(temp1, "WINGDNG2.TTF");
                    string WindingPath = Path.Combine(temp1, "wingding.ttf");
                    string arialPath = Path.Combine(temp1, "arial.ttf");
                    string arialBPath = Path.Combine(temp1, "arialbd.ttf");
                    FontFactory.Register(arialPath, arial);
                    FontFactory.Register(arialBPath, arialB);
                    FontFactory.Register(WindingPath, Winding);
                    FontFactory.Register(Winding2Path, Winding2);
                    //Crear fuentes
                    iTextSharp.text.Font ArialB10 = FontFactory.GetFont(arialB, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font ArialB9 = FontFactory.GetFont(arialB, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial10 = FontFactory.GetFont(arial, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial9 = FontFactory.GetFont(arial, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Winding29 = FontFactory.GetFont(Winding2, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Winding9 = FontFactory.GetFont(Winding, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    //Columnas con espacios en blanco
                    PdfPCell space1 = new PdfPCell(); //1 Column Title blank
                    space1.BorderWidth = 0.0f;
                    space1.Colspan = 1;
                    PdfPCell space2 = new PdfPCell(); //2 Column Title blank
                    space2.BorderWidth = 0.0f;
                    space2.Colspan = 2;
                    PdfPCell space3 = new PdfPCell(); //3 Column Title blank
                    space3.BorderWidth = 0.0f;
                    space3.MinimumHeight = 2;
                    space3.Colspan = 3;
                    PdfPCell space5 = new PdfPCell(); //4 Column Title blank
                    space5.BorderWidth = 0.0f;
                    space5.Colspan = 5;

                    //Generar documento
                    PdfPTable TbRev = new PdfPTable(5);
                    TbRev.WidthPercentage = 100;
                    TbRev.SetWidths(new float[] {  1.0f, 1.0f, 1.0f, 1.0f, 1.0f });
                    TbRev.HorizontalAlignment = Element.ALIGN_LEFT;
                    TbRev.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    //Titulos de documento
                    PdfPCell TitleR = new PdfPCell(new Phrase(TitleHead1, Arial10));
                    TitleR.BorderWidth = 0.0f;
                    TitleR.HorizontalAlignment = Element.ALIGN_CENTER;
                    TitleR.Colspan = 5;
                    TbRev.AddCell(TitleR);
                    TbRev.AddCell(space5); TbRev.AddCell(space5);
                    string temp = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory)) + "\\IMG_Source";


                    string[] colNames = { "CompId_FK", "Lugar", "RegRevId", "CodeBar", "Numext", "FileNameQR"};
                    int suma = 0, resta = 5;
                    foreach (DataRow row in dtpost.Rows)
                    {
                        PdfPTable TbSub = new PdfPTable(1);
                        TbSub.WidthPercentage = 100;
                        TbSub.SetWidths(new float[] { 1.5f });
                        TbSub.HorizontalAlignment = Element.ALIGN_LEFT;
                        string compid_fk = row["CompId_FK"].ToString();
                        string subt1;
                        if(compid_fk == "2")
                        {
                            subt1 = "Cielo Manufacturing";
                        }
                        else
                        {
                            subt1 = "Monty Industries";
                        }
                        PdfPCell TComp = new PdfPCell(new Phrase(subt1, ArialB10));
                        TComp.BorderWidth = 0.5f;
                        TComp.HorizontalAlignment = Element.ALIGN_CENTER;
                        TComp.Colspan = 1;
                        TbSub.AddCell(TComp);
                        string numExt = "EXTINTOR # " + row["Numext"].ToString();
                        PdfPCell CNumExt = new PdfPCell(new Phrase(numExt, ArialB10));
                        CNumExt.BorderWidth = 0.5f;
                        CNumExt.HorizontalAlignment = Element.ALIGN_CENTER;
                        CNumExt.Colspan = 1;
                        TbSub.AddCell(CNumExt);
                        PdfPCell CSpace = new PdfPCell(new Phrase("", ArialB9));
                        CSpace.BorderWidth = 0.5f;
                        CSpace.HorizontalAlignment = Element.ALIGN_CENTER;
                        CSpace.MinimumHeight = 10;
                        CSpace.Colspan = 1;
                        TbSub.AddCell(CSpace);
                        PdfPCell CSpaceBT = new PdfPCell(new Phrase("", ArialB9));
                        CSpaceBT.BorderWidth = 0.0f;
                        CSpaceBT.BorderWidthTop = 0.5f;
                        CSpaceBT.BorderWidthLeft = 0.5f;
                        CSpaceBT.BorderWidthRight = 0.5f;
                        CSpaceBT.HorizontalAlignment = Element.ALIGN_CENTER;
                        CSpaceBT.MinimumHeight = 20;
                        CSpaceBT.Colspan = 1;
                        TbSub.AddCell(CSpaceBT);
                        
                        string filenameimg = row["FileNameQR"].ToString()+".png";
                        string pathFileimg = Path.Combine(temp, filenameimg);
                        string fileimg = pathFileimg;
                        iTextSharp.text.Image png = iTextSharp.text.Image.GetInstance(fileimg);
                        png.ScalePercent(25);
                        PdfPCell cellimg = new PdfPCell(png);
                        cellimg.BorderWidth = 0.0f;
                        cellimg.BorderWidthLeft = 0.5f;
                        cellimg.BorderWidthRight = 0.5f;
                        cellimg.HorizontalAlignment = Element.ALIGN_CENTER;
                        TbSub.AddCell(cellimg);

                        PdfPCell CSpaceBB = new PdfPCell(new Phrase("", ArialB9));
                        CSpaceBB.BorderWidth = 0.0f;
                        CSpaceBB.BorderWidthBottom = 0.5f;
                        CSpaceBB.BorderWidthLeft = 0.5f;
                        CSpaceBB.BorderWidthRight = 0.5f;
                        CSpaceBB.HorizontalAlignment = Element.ALIGN_CENTER;
                        CSpaceBB.MinimumHeight = 20;
                        CSpaceBB.Colspan = 1;
                        TbSub.AddCell(CSpaceBB);
                        TbSub.AddCell(space1);

                        TbRev.AddCell(TbSub);
                        suma = suma + 1;
                        if (suma > 5)
                        {
                            suma = 1;
                        }
                    }

                    int sobrante = resta - suma;
                    //Agregar llenado
                    if (sobrante > 0)
                    {
                        PdfPCell CSpace = new PdfPCell(new Phrase("", ArialB9));
                        CSpace.BorderWidth = 0.0f;
                        CSpace.HorizontalAlignment = Element.ALIGN_CENTER;
                        CSpace.Colspan = sobrante;
                        TbRev.AddCell(CSpace);
                    }
                    HCDoc.Add(TbRev);
                    //Cerrar documento
                    HCDoc.Close();
                    writer.Close();
                }
            }
        }

        public static void GenerateQRCompany(string pathFile, DataTable dtpost, DataTable areas, string compId, string yearReg)
        {
            string TitleHead1;
            if (compId == "2")
            {
                TitleHead1 = "Código QR EXTINTORES CIELO MANUFACTURING S.A DE C.V. " + yearReg;
            }
            else if (compId == "1")
            {
                TitleHead1 = "Codigo QR EXTINTORES MONTY INDUSTRIES S.A DE C.V. (MOTUL) " + yearReg;
            }
            else
            {
                TitleHead1 = "Codigo QR EXTINTORES MONTY INDUSTRIES S.A DE C.V. (MAXCANU) " + yearReg;
            }
            string Fullpath = pathFile + ".pdf";
            using (FileStream HeadCount = new FileStream(Fullpath, FileMode.Create))
            {
                using (Document HCDoc = new Document(PageSize.LETTER.Rotate(), 25.0f, 25.0f, 10.0f, 5.0f))
                {
                    PdfWriter writer = PdfWriter.GetInstance(HCDoc, HeadCount);
                    HCDoc.Open();
                    //Registrar fuentes de formato
                    string arial = "Arial", arialB = "Arial Bold";
                    string temp1 = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory)) + "\\Fuentes";
                    string arialPath = Path.Combine(temp1, "arial.ttf");
                    string arialBPath = Path.Combine(temp1, "arialbd.ttf");
                    FontFactory.Register(arialPath, arial);
                    FontFactory.Register(arialBPath, arialB);
                    //Crear fuentes
                    iTextSharp.text.Font ArialB10 = FontFactory.GetFont(arialB, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font ArialB9 = FontFactory.GetFont(arialB, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial10 = FontFactory.GetFont(arial, 10, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial9 = FontFactory.GetFont(arial, 9, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    iTextSharp.text.Font Arial8 = FontFactory.GetFont(arial, 8, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                    //Columnas con espacios en blanco
                    PdfPCell space1 = new PdfPCell(); //1 Column Title blank
                    space1.BorderWidth = 0.0f;
                    space1.Colspan = 1;
                    PdfPCell space2 = new PdfPCell(); //2 Column Title blank
                    space2.BorderWidth = 0.0f;
                    space2.Colspan = 2;
                    PdfPCell space3 = new PdfPCell(); //3 Column Title blank
                    space3.BorderWidth = 0.0f;
                    space3.Colspan = 3;
                    PdfPCell space4 = new PdfPCell(); //4 Column Title blank
                    space4.BorderWidth = 0.0f;
                    space4.Colspan = 4;
                    PdfPCell space5 = new PdfPCell(); //5 Column Title blank
                    space5.BorderWidth = 0.0f;
                    space5.Colspan = 5;

                    //Crear formato de documento
                    PdfPTable TbRev = new PdfPTable(5);
                    TbRev.WidthPercentage = 100;
                    TbRev.SetWidths(new float[] { 1.0f, 1.0f, 1.0f, 1.0f, 1.0f });
                    TbRev.HorizontalAlignment = Element.ALIGN_LEFT;
                    TbRev.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER;
                    TbRev.HeaderRows = 1;

                    //Titulo menu principal
                    PdfPCell CT1 = new PdfPCell(new Phrase(TitleHead1, Arial10));
                    CT1.BorderWidth = 0.0f;
                    CT1.HorizontalAlignment = Element.ALIGN_CENTER;
                    CT1.Colspan = 5;
                    TbRev.AddCell(CT1);
                    TbRev.AddCell(space5); TbRev.AddCell(space5);

                    //Obtener Raiz donde se guardan los QR
                    string temp = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory)) + "\\IMG_Source";
                    //Abrir ciclo de areas
                    //Generar documento
                    int suma = 0, resta = 5;
                    bool readed = false;
                    foreach (DataRow arearow in areas.Rows)
                    {
                        string NombreAv = arearow["NombreAV"].ToString();
                        string AvClasif = arearow["AreaVehId_FK"].ToString();
                        //Titulo menu principal
                        foreach (DataRow row in dtpost.Rows)
                        {
                            string areaVehInd = row["AreaVehId"].ToString();
                            if (AvClasif == areaVehInd)
                            {
                                PdfPTable TbSub = new PdfPTable(1);
                                TbSub.WidthPercentage = 100;
                                TbSub.SetWidths(new float[] { 1.5f });
                                TbSub.HorizontalAlignment = Element.ALIGN_LEFT;
                                if (readed != true)
                                {
                                    PdfPCell CT2 = new PdfPCell(new Phrase(NombreAv, Arial8));
                                    CT2.BorderWidth = 0.5f;
                                    CT2.HorizontalAlignment = Element.ALIGN_LEFT;
                                    CT2.VerticalAlignment = Element.ALIGN_TOP;
                                    CT2.MinimumHeight = 10;
                                    CT2.Colspan = 1;
                                    TbSub.AddCell(CT2);
                                }
                                else
                                {
                                    PdfPCell CT2 = new PdfPCell(new Phrase("", Arial8));
                                    CT2.BorderWidth = 0.0f;
                                    CT2.HorizontalAlignment = Element.ALIGN_LEFT;
                                    CT2.MinimumHeight = 10;
                                    CT2.Colspan = 1;
                                    TbSub.AddCell(CT2);
                                }
                                string compid_fk = row["CompId_FK"].ToString();
                                string subt1;
                                if (compid_fk == "2")
                                {
                                    subt1 = "Cielo Manufacturing";
                                }
                                else
                                {
                                    subt1 = "Monty Industries";
                                }
                                PdfPCell TComp = new PdfPCell(new Phrase(subt1, ArialB10));
                                TComp.BorderWidth = 0.5f;
                                TComp.HorizontalAlignment = Element.ALIGN_CENTER;
                                TComp.Colspan = 1;
                                TbSub.AddCell(TComp);
                                string numExt = "EXTINTOR # " + row["Numext"].ToString();
                                PdfPCell CNumExt = new PdfPCell(new Phrase(numExt, ArialB10));
                                CNumExt.BorderWidth = 0.5f;
                                CNumExt.HorizontalAlignment = Element.ALIGN_CENTER;
                                CNumExt.Colspan = 1;
                                TbSub.AddCell(CNumExt);
                                PdfPCell CSpace = new PdfPCell(new Phrase("", ArialB9));
                                CSpace.BorderWidth = 0.5f;
                                CSpace.HorizontalAlignment = Element.ALIGN_CENTER;
                                CSpace.MinimumHeight = 10;
                                CSpace.Colspan = 1;
                                TbSub.AddCell(CSpace);
                                PdfPCell CSpaceBT = new PdfPCell(new Phrase("", ArialB9));
                                CSpaceBT.BorderWidth = 0.0f;
                                CSpaceBT.BorderWidthTop = 0.5f;
                                CSpaceBT.BorderWidthLeft = 0.5f;
                                CSpaceBT.BorderWidthRight = 0.5f;
                                CSpaceBT.HorizontalAlignment = Element.ALIGN_CENTER;
                                CSpaceBT.MinimumHeight = 20;
                                CSpaceBT.Colspan = 1;
                                TbSub.AddCell(CSpaceBT);

                                string filenameimg = row["FileNameQR"].ToString() + ".png";
                                string pathFileimg = Path.Combine(temp, filenameimg);
                                string fileimg = pathFileimg;
                                iTextSharp.text.Image png = iTextSharp.text.Image.GetInstance(fileimg);
                                png.ScalePercent(25);
                                PdfPCell cellimg = new PdfPCell(png);
                                cellimg.BorderWidth = 0.0f;
                                cellimg.BorderWidthLeft = 0.5f;
                                cellimg.BorderWidthRight = 0.5f;
                                cellimg.HorizontalAlignment = Element.ALIGN_CENTER;
                                TbSub.AddCell(cellimg);

                                PdfPCell CSpaceBB = new PdfPCell(new Phrase("", ArialB9));
                                CSpaceBB.BorderWidth = 0.0f;
                                CSpaceBB.BorderWidthBottom = 0.5f;
                                CSpaceBB.BorderWidthLeft = 0.5f;
                                CSpaceBB.BorderWidthRight = 0.5f;
                                CSpaceBB.HorizontalAlignment = Element.ALIGN_CENTER;
                                CSpaceBB.MinimumHeight = 20;
                                CSpaceBB.Colspan = 1;
                                TbSub.AddCell(CSpaceBB);
                                TbRev.AddCell(TbSub);
                                suma = suma + 1;
                                if (suma > 5)
                                {
                                    suma = 1;
                                }
                                readed = true;
                            }
                            else { readed = false; }
                        }
                    }
                    int sobrante = resta - suma;
                    //Agregar llenado
                    if (sobrante > 0)
                    {
                        PdfPCell CSpace = new PdfPCell(new Phrase("", ArialB9));
                        CSpace.BorderWidth = 0.0f;
                        CSpace.HorizontalAlignment = Element.ALIGN_CENTER;
                        CSpace.Colspan = sobrante;
                        TbRev.AddCell(CSpace);
                    }
                    HCDoc.Add(TbRev);
                    //Cerrar documento
                    HCDoc.Close();
                    writer.Close();
                }
            }
        }

        public class ITextEvents : PdfPageEventHelper
        {
            // This is the contentbyte object of the writer
            PdfContentByte cb;

            // we will put the final number of pages in a template
            PdfTemplate headerTemplate, footerTemplate;

            // this is the BaseFont we are going to use for the header / footer
            BaseFont bf = null;
            // This keeps track of the creation time
            DateTime PrintTime = DateTime.Now;

            #region Fields
            private string _header;
            private string compId;

            public ITextEvents(string compId)
            {
                this.compId = compId;
            }
            #endregion

            #region Properties
            public string Header
            {
                get { return _header; }
                set { _header = value; }
            }
            #endregion

            public override void OnOpenDocument(PdfWriter writer, Document document)
            {
                try
                {
                    PrintTime = DateTime.Now;
                    bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    cb = writer.DirectContent;
                    headerTemplate = cb.CreateTemplate(100, 100);
                    footerTemplate = cb.CreateTemplate(100, 20);
                }
                catch (DocumentException de)
                {
                }
                catch (System.IO.IOException ioe)
                {
                }
            }

            public override void OnEndPage(iTextSharp.text.pdf.PdfWriter writer, iTextSharp.text.Document document)
            {
                base.OnEndPage(writer, document);
                iTextSharp.text.Font baseFontNormal = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
                iTextSharp.text.Font baseFontBig = new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12f, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);
                Phrase p1Header = new Phrase("Sample Header Here", baseFontNormal);

                //Create PdfTable object
                PdfPTable pdfTab = new PdfPTable(3);

                //We will have to create separate cells to include image logo and 2 separate strings
                //Row 1
                PdfPCell pdfCell1 = new PdfPCell();
                PdfPCell pdfCell2 = new PdfPCell(p1Header);
                PdfPCell pdfCell3 = new PdfPCell();
                String text = "SEGUIMIENTO A LAS ANOMALIAS:";
                string TitleHead1 = "";
                if (compId == "2")
                {
                    TitleHead1 = "CIELO MANUFACTURING S.A. DE C.V.";
                }
                else
                {
                    TitleHead1 = "MONTY INDUSTRIES S.A DE C.V";
                }
                string Subtitle1 = "FORMATO DE REVISIÓN MENSUAL DE EXTINTORES";
                //Add paging to header
                {
                    //Title
                    cb.BeginText();
                    cb.SetFontAndSize(bf, 10);
                    cb.SetTextMatrix(document.PageSize.GetLeft(320), document.PageSize.GetTop(30));
                    cb.ShowText(TitleHead1);
                    cb.EndText();
                    float len = bf.GetWidthPoint(text, 12);
                    //Adds "12" in Page 1 of 12
                    cb.AddTemplate(headerTemplate, document.PageSize.GetRight(200) + len, document.PageSize.GetTop(40));
                    //Subtitle
                    cb.BeginText();
                    cb.SetFontAndSize(bf, 10);
                    cb.SetTextMatrix(document.PageSize.GetLeft(270), document.PageSize.GetTop(45));
                    cb.ShowText(Subtitle1);
                    cb.EndText();
                    float len2 = bf.GetWidthPoint(text, 12);
                    //Adds "12" in Page 1 of 12
                    cb.AddTemplate(headerTemplate, document.PageSize.GetRight(200) + len2, document.PageSize.GetTop(45));
                }
                //Add paging to footer
                {
                    cb.BeginText();
                    cb.SetFontAndSize(bf, 10);
                    cb.SetTextMatrix(document.PageSize.GetLeft(60), document.PageSize.GetBottom(100));
                    cb.ShowText(text);
                    cb.EndText();
                    float len = bf.GetWidthPoint(text, 8);
                    cb.AddTemplate(footerTemplate, document.PageSize.GetRight(190) + len, document.PageSize.GetBottom(10));
                    cb.MoveTo(230, document.PageSize.GetBottom(100));
                    cb.LineTo(document.PageSize.Width - 40, document.PageSize.GetBottom(100));
                    cb.Stroke();
                    cb.MoveTo(40, document.PageSize.GetBottom(83));
                    cb.LineTo(document.PageSize.Width - 40, document.PageSize.GetBottom(83));
                    cb.Stroke();
                    cb.MoveTo(40, document.PageSize.GetBottom(66));
                    cb.LineTo(document.PageSize.Width - 40, document.PageSize.GetBottom(66));
                    cb.Stroke(); 
                    cb.MoveTo(40, document.PageSize.GetBottom(49));
                    cb.LineTo(document.PageSize.Width - 40, document.PageSize.GetBottom(49));
                    cb.Stroke();
                    cb.MoveTo(40, document.PageSize.GetBottom(32));
                    cb.LineTo(document.PageSize.Width - 40, document.PageSize.GetBottom(32));
                    cb.Stroke();
                }
                
                //Row 2
                PdfPCell pdfCell4 = new PdfPCell(new Phrase("Sub Header Description", baseFontNormal));
                //Row 3 
                PdfPCell pdfCell5 = new PdfPCell(new Phrase("Date:" + PrintTime.ToShortDateString(), baseFontBig));
                PdfPCell pdfCell6 = new PdfPCell();
                PdfPCell pdfCell7 = new PdfPCell(new Phrase("TIME:" + string.Format("{0:t}", DateTime.Now), baseFontBig));

                //set the alignment of all three cells and set border to 0
                pdfCell1.HorizontalAlignment = Element.ALIGN_CENTER;
                pdfCell2.HorizontalAlignment = Element.ALIGN_CENTER;
                pdfCell3.HorizontalAlignment = Element.ALIGN_CENTER;
                pdfCell4.HorizontalAlignment = Element.ALIGN_CENTER;
                pdfCell5.HorizontalAlignment = Element.ALIGN_CENTER;
                pdfCell6.HorizontalAlignment = Element.ALIGN_CENTER;
                pdfCell7.HorizontalAlignment = Element.ALIGN_CENTER;

                pdfCell2.VerticalAlignment = Element.ALIGN_BOTTOM;
                pdfCell3.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfCell4.VerticalAlignment = Element.ALIGN_TOP;
                pdfCell5.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfCell6.VerticalAlignment = Element.ALIGN_MIDDLE;
                pdfCell7.VerticalAlignment = Element.ALIGN_MIDDLE;

                pdfCell4.Colspan = 3;

                pdfCell1.Border = 0;
                pdfCell2.Border = 0;
                pdfCell3.Border = 0;
                pdfCell4.Border = 0;
                pdfCell5.Border = 0;
                pdfCell6.Border = 0;
                pdfCell7.Border = 0;

                //add all three cells into PdfTable
                //pdfTab.AddCell(pdfCell1);
                //pdfTab.AddCell(pdfCell2);
                //pdfTab.AddCell(pdfCell3);
                //pdfTab.AddCell(pdfCell4);
                //pdfTab.AddCell(pdfCell5);
                //pdfTab.AddCell(pdfCell6);
                //pdfTab.AddCell(pdfCell7);

                pdfTab.TotalWidth = document.PageSize.Width - 80f;
                pdfTab.WidthPercentage = 70;
                //pdfTab.HorizontalAlignment = Element.ALIGN_CENTER;    

                //call WriteSelectedRows of PdfTable. This writes rows from PdfWriter in PdfTable
                //first param is start row. -1 indicates there is no end row and all the rows to be included to write
                //Third and fourth param is x and y position to start writing
                pdfTab.WriteSelectedRows(0, -1, 40, document.PageSize.Height - 30, writer.DirectContent);
                //set pdfContent value

                //Move the pointer and draw line to separate header section from rest of page
                //cb.MoveTo(40, document.PageSize.Height - 100);
                //cb.LineTo(document.PageSize.Width - 40, document.PageSize.Height - 100);
                //cb.Stroke();

                //Move the pointer and draw line to separate footer section from rest of page
                //cb.MoveTo(40, document.PageSize.GetBottom(30));
                //cb.LineTo(document.PageSize.Width - 40, document.PageSize.GetBottom(30));
                //cb.Stroke();

                cb.MoveTo(40, document.PageSize.GetBottom(30));
                //cb.LineTo(document.PageSize.Width - 40, document.PageSize.GetBottom(30));
                cb.Stroke();
            }

            public override void OnCloseDocument(PdfWriter writer, Document document)
            {
                base.OnCloseDocument(writer, document);

                /*headerTemplate.BeginText();
                headerTemplate.SetFontAndSize(bf, 12);
                headerTemplate.SetTextMatrix(0, 0);
                headerTemplate.ShowText((writer.PageNumber - 1).ToString());
                headerTemplate.EndText();

                footerTemplate.BeginText();
                footerTemplate.SetFontAndSize(bf, 8);
                footerTemplate.SetTextMatrix(0, 0);
                footerTemplate.ShowText((writer.PageNumber).ToString());
                footerTemplate.EndText();*/
            }
        }
    }
}
