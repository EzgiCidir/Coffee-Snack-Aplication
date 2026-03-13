using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace WinFormsApp1
{
    internal class cOdeme
    {
        cGenel gnl = new cGenel();
        #region Fields
        private int _OdemeID;
        private int _AdisyonID;
        private int _odemeTurId;
        private decimal _AraToplam;
        private decimal _Indirim;
        private decimal _Kdvtutari;
        private decimal _GenelToplam;
        private DateTime _Tarih;
        private int _MusteriId;
        #endregion
        
        #region Properties
        public int OdemeNo
        {
            get { return _OdemeID; }
            set { _OdemeID = value; }
        }

        public int AdisyonID
        {
            get { return _AdisyonID; }
            set { _AdisyonID = value; }
        }

        public int odemeTurId
        {
            get { return _odemeTurId; }
            set { _odemeTurId = value; }
        }

        public decimal AraToplam
        {
            get { return _AraToplam; }
            set { _AraToplam = value; }
        }

        public decimal Indirim
        {
            get { return _Indirim; }
            set { _Indirim = value; }
        }

        public decimal KdvTutari
        {
            get { return _Kdvtutari; }
            set { _Kdvtutari = value; }
        }

        public decimal GenelToplam
        {
            get { return _GenelToplam; }
            set { _GenelToplam = value; }
        }

        public DateTime Tarih
        {
            get { return _Tarih; }
            set { _Tarih = value; }
        }

        public int MusteriId
        {
            get { return _MusteriId; }
            set { _MusteriId = value; }
        }
        #endregion

        //Müşterinin masa hesabını kapatıyoruz
        public bool billClose(cOdeme bill)
        {
            bool result = false;

            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Insert Into hesapOdemelerı(ADISYONID,ODEMETURID,MUSTERIID,ARATOPLAM,KDVTUTARI,INDIRIM,TOPLAMTUTAR) values (@ADISYONID,@ODEMETURID,@MUSTERIID,@ARATOPLAM,@KDVTUTARI,@INDIRIM,@TOPLAMTUTAR)", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                cmd.Parameters.Add("@ADISYONID", SqlDbType.Int).Value = bill.AdisyonID;
                cmd.Parameters.Add("@ODEMETURID", SqlDbType.Int).Value = bill.odemeTurId;
                cmd.Parameters.Add("@MUSTERIID", SqlDbType.Int).Value = bill.MusteriId;
                cmd.Parameters.Add("@ARATOPLAM", SqlDbType.Money).Value = bill.AraToplam;
                cmd.Parameters.Add("@KDVTUTARI", SqlDbType.Money).Value = bill.KdvTutari;
                cmd.Parameters.Add("@INDIRIM", SqlDbType.Money).Value = bill.Indirim;
                cmd.Parameters.Add("@TOPLAMTUTAR", SqlDbType.Money).Value = bill.GenelToplam;



                result = Convert.ToBoolean(cmd.ExecuteNonQuery());
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
                throw;
            }
            finally
            {
                con.Dispose();
                con.Close();
            }

            return result;
        }

        //Müşterinin toplam harcamasını buluyoruz
        public decimal sumTotalforClientId(int clientId)
        {
            decimal total = 0;

            SqlConnection con = new SqlConnection(gnl.conString);

            SqlCommand cmd = new SqlCommand("Select sum(TOPLAMTUTAR) as total from hesapOdemeleri Where MUSTERIID=@clientId", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                cmd.Parameters.Add("clientId", SqlDbType.Int).Value = clientId;
                total = Convert.ToDecimal(cmd.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                string hata = ex.Message;
                throw;
            }
            finally
            {
                con.Dispose();
                con.Close();
            }

            return total;
        }

        

    }
}
