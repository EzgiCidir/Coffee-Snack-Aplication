using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;   
using System.Linq;
using System.Text;

namespace WinFormsApp1
{
    internal class cPaketler
    {
        cGenel gnl = new cGenel();

        #region fields
        private int _ID;
        private int _AdditionID;
        private int _ClientId;
        private string _Description;
        private int _State;
        private int _Paytypeid;
        #endregion

        #region Properties
        public int ID
        {
            get { return _ID; }
            set { _ID = value; }
        }

        public int AdditionID
        {
            get { return _AdditionID; }
            set { _AdditionID = value; }
        }

        public int ClientId
        {
            get { return _ClientId; }
            set { _ClientId = value; }
        }

        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }

        public int State
        {
            get { return _State; }
            set { _State = value; }
        }

        public int Paytypeid
        {
            get { return _Paytypeid; }
            set { _Paytypeid = value; }
        }
        #endregion

        //Paket Servisi Açma
        public bool OrderServiceOpen(cPaketler order)
        {
            bool result = false;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Insert Into paketSiparis(ADISYONID,MUSTERIID,ODEMETURID,ACIKLAMA)values(@ADISYONID,@MUSTERIID,@ODEMETURID,@ACIKLAMA)", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                cmd.Parameters.Add("@ADISYONID", SqlDbType.Int).Value = order._AdditionID;
                cmd.Parameters.Add("@MUSTERIID", SqlDbType.Int).Value = order.ClientId;
                cmd.Parameters.Add("@ODEMETURID", SqlDbType.Int).Value = order._Paytypeid;
                cmd.Parameters.Add("@ACIKLAMA", SqlDbType.VarChar).Value = order._Description;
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

        //Paket Servisi Kapatma
        public void OrderServiceClose(int AdditionID)
        {

            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Update paketSiparisi set paketSiparisi.durum=1 from paketSiparisi Inner Join  adisyonlar on paketSiparisi.ADISYONID=adisyonlar.ID where paketSiparisi.ADISYONID=@AdditionID", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                cmd.Parameters.Add("@ADISYONID", SqlDbType.Int).Value = AdditionID;

                Convert.ToBoolean(cmd.ExecuteNonQuery());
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


        }

        //Açılan adisyon ve paket siparişe ait ön girilen ödeme tür ıd
        public int OdemeTurIDGetir(int adisyonId)
        {
            int odemeTurID = 0;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Select paketSiparisi.ODEMETURID from paketSiparisi Inner Join Adisyonlar on paketSiparisi.ADISYONID=Adisyonlar.ID" +
                " where adisyonlar.ID =@adisyonId", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                cmd.Parameters.Add("@adisyonId", SqlDbType.Int).Value = adisyonId;


                odemeTurID = Convert.ToInt32(cmd.ExecuteScalar());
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
            return odemeTurID;
        }

        //Sipariş kontrol için müşteriye ait açık olan ve en son adisyon id'sini getirme 
        //Bir müşterinin birden fazla adisyonu olabilir ama sadece bir tanesi açık olabilir 
        public int musteriSonAdisyonIDGetir(int musteriID)
        {

            {
                int no = 0;

                SqlConnection con = new SqlConnection(gnl.conString);
                SqlCommand cmd = new SqlCommand("Select adisyonlar.ID from adisyonlar Inner Join paketSiparisi on paketSiparisi.ADISYONID=Adisyonlar.ID" +
                    " where (adisyonlar.Durum=0) and (paketSiparisi.DURUM=0) AND paketSiparisi.MUSTERIID=@musteriID", con);

                try
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    cmd.Parameters.Add("@musteriID", SqlDbType.Int).Value = musteriID;


                    no = Convert.ToInt32(cmd.ExecuteScalar());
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

                return no;
            }
        }

        //Müşteri arama ekranında adisyon bul butonu adisyon açık mı değil mi komtrol.
        public bool getCheckOpenAdditionID(int additionID)
        {
            bool result = false;
            SqlConnection con = new SqlConnection(gnl.conString);
            SqlCommand cmd = new SqlCommand("Select * from adisyonlar where (DURUM=0) and (ID=@additionID)", con);

            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }

                cmd.Parameters.Add("@additionID", SqlDbType.Int).Value = additionID;

                result = Convert.ToBoolean(cmd.ExecuteScalar());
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

            
        }
    }

    
