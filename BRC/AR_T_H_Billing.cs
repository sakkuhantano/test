using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WAL;
using WAL.BR;

namespace UTL1.BRC
{
    public class AR_T_H_Billing : BRInteractionBase
    {

        public DataTable SelectSLTelephoneNoByPeriod(string MaxRecord, string Condition){
            SqlCommand cmdToExecute = new SqlCommand();
            cmdToExecute.CommandText = "SELECT TOP " + MaxRecord + " d.PhoneNo " + 
                                       "FROM AR_T_D_Billing_Phone d, AR_T_H_Billing H " + 
                                       "WHERE d.keyhd=h.keyhd and h.CompanyID = @CompanyID " + 
                                       "AND h.LocationID = @LocationID " + 
                                       (Condition != string.Empty ? " AND " + Condition : "") + 
                                       "Order By d.PhoneNo ";
            cmdToExecute.CommandType = CommandType.Text;

            DataTable toReturn = new DataTable("AR_T_H_Billing");
            SqlDataAdapter adapter = new SqlDataAdapter(cmdToExecute);

            cmdToExecute.Connection = _mainConnection;

            try
            {
                cmdToExecute.Parameters.AddWithValue("@CompanyID", CompanyID);
                cmdToExecute.Parameters.AddWithValue("@LocationID", LocationID);

                _mainConnection.Open();

                adapter.Fill(toReturn);

                return toReturn;

            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);

            }
            finally
            {
                _mainConnection.Close();
                cmdToExecute.Dispose();
                adapter.Dispose();
            }

        }

        public string CompanyID { get; set; }
        public string LocationID { get; set; }
    }


}