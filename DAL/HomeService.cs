using Newtonsoft.Json;
using SchoolManagement.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Web.UI.WebControls;

namespace SchoolManagement.DAL
{
    public class HomeService
    {
        string connection = ConfigurationManager.ConnectionStrings["my_connection"].ConnectionString;
        private string jsonFromFile;

        //public ResponseModel<string> AddSchoolData(SchoolData_modal sdm)
        //{
        //    try
        //    {
        //        ResponseModel<string> response = new ResponseModel<string>();
        //        using (SqlConnection conn = new SqlConnection(connection))
        //        {
        //            SqlCommand cmd = new SqlCommand("usp_addschooldata", conn);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@schoolname", sdm.SchoolName);
        //            cmd.Parameters.AddWithValue("@schooladdress", sdm.SchoolAddress);
        //            cmd.Parameters.AddWithValue("@facuailityname", sdm.FacualityName);
        //            cmd.Parameters.AddWithValue("@facuailityaddress", sdm.FacualityAddress);
        //            conn.Open();
        //            int i = cmd.ExecuteNonQuery();
        //            if (i > 0)
        //            {
        //                response.status = true;
        //                response.message = "Data Saved Successfully";
        //            }
        //            else
        //            {
        //                response.status = false;
        //                response.message = "Unable to save data";
        //            }
        //        }
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public ResponseModel<List<SchoolData_modal>> ShowSchoolData(string searchschollname)
        //{
        //    try
        //    {
        //        using (SqlConnection conn = new SqlConnection(connection))
        //        {
        //            DataTable dt = new DataTable();
        //            ResponseModel<List<SchoolData_modal>> response = new ResponseModel<List<SchoolData_modal>>();
        //            List<SchoolData_modal> list=new List<SchoolData_modal> ();
        //            SqlCommand cmd = new SqlCommand("usp_schooldatalist", conn);
        //            cmd.CommandType= CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@searchschool", (object)searchschollname ?? DBNull.Value);
        //            SqlDataAdapter sda=new SqlDataAdapter(cmd);
        //            sda.Fill(dt);
        //            //conn.Open();
        //            //SqlDataReader rdr = cmd.ExecuteReader();
        //            //while (rdr.Read())
        //            //{
        //            //    SchoolData_modal sdm = new SchoolData_modal();
        //            //    sdm.Id = Convert.ToInt32(rdr["id"]);
        //            //    sdm.Sr_No = Convert.ToInt32(rdr["Sr_no"]);
        //            //    sdm.SchoolName = rdr["schoolname"].ToString();
        //            //    sdm.SchoolAddress = rdr["schooladdress"].ToString();
        //            //    sdm.FacualityName = rdr["facuailityname"].ToString();
        //            //    sdm.FacualityAddress = rdr["facuailityaddress"].ToString();
        //            //    list.Add(sdm);   
        //            //}
        //            if (dt.Rows.Count>0)
        //            {

        //                // string jsonData = Newtonsoft.Json.JsonConvert.SerializeObject(dt);
        //                //list = Newtonsoft.Json.JsonConvert.DeserializeObject<List<SchoolData_modal>>(jsonData);

        //                //use above or below both same

        //                //Write json data into a file.
        //                string writejsonData = JsonConvert.SerializeObject(dt);
        //                string filePath = @"E:/WriteJsonData/schoolinformation.json";
        //                File.WriteAllText(filePath, writejsonData);
        //                dt.AcceptChanges();


        //                list = JsonConvert.DeserializeObject<List<SchoolData_modal>>(writejsonData);
        //                response.Data = list;
        //                response.message = "Data fetched successfully";
        //                response.status = true;
        //            }
        //            else
        //            {
        //                response.Data = null;
        //                response.message = "Unable to fetched data";
        //                response.status = false;
        //            }
        //            return response;
        //        }
        //            //response.status = true;
        //            //response.message = "Data fetched successfully";
        //            //response.Data = list;
        //            //return response;
        //            //}
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        

        /*use this code for dataset*/
        /*
         sda.Fill(ds);   // DataSet fill kiya

    // DataSet ke andar multiple tables ho sakti hai, lekin aapko sirf first table chahiye
    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
    {
        DataTable dt = ds.Tables[0];

        // Option 1: Loop karke list fill karna
        foreach (DataRow row in dt.Rows)
        {
            SchoolData_modal sdm = new SchoolData_modal();
            sdm.Id = Convert.ToInt32(row["id"]);
            sdm.Sr_No = Convert.ToInt32(row["Sr_no"]);
            sdm.SchoolName = row["schoolname"].ToString();
            sdm.SchoolAddress = row["schooladdress"].ToString();
            sdm.FacualityName = row["facuailityname"].ToString();
            sdm.FacualityAddress = row["facuailityaddress"].ToString();

            list.Add(sdm);
        }

        // Option 2: Agar direct JSON se list chahiye
        // string jsonData = JsonConvert.SerializeObject(dt);
        // list = JsonConvert.DeserializeObject<List<SchoolData_modal>>(jsonData);

        response.Data = list;
        response.message = "Data fetched successfully";
        response.status = true;
    }
    else
    {
        response.Data = null;
        response.message = "Unable to fetch data";
        response.status = false;
    }

    return response;
}
         */
        //public ResponseModel<string> DeleteSchoolData(int id)
        //{
        //    try
        //    {
        //        using (SqlConnection sqlcon=new SqlConnection(connection))
        //        {
        //            ResponseModel<string> response = new ResponseModel<string>();
        //            SqlCommand cmd = new SqlCommand("usp_deleteschooldata",sqlcon);
        //            cmd.CommandType= CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@id",Convert.ToInt32(id));
        //            sqlcon.Open();
        //            int i = cmd.ExecuteNonQuery();
        //            if (i>0)
        //            {
        //                response.status = true;
        //                response.message = "Data Deleted Successfully";
        //            }
        //            else
        //            {
        //                response.status = false;
        //                response.message = "Unable to delete data";
        //            }
        //            return response;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public ResponseModel<SchoolData_modal> GetStudentDetailsById(int id)
        //{
        //    /*
        //     2. ResponseModel<SchoolData_modal>
        //     Ye method ka return type hai.
        //     Matlab jab ye method chalega to ye ek object return karega jo 
        //     ResponseModel<T> generic class ka hoga, jisme T = SchoolData_modal hai.
        //     So, iska matlab hai ki return value kuch aisi hogi:
        //     👉 ResponseModel ke andar ek SchoolData_modal object hoga.
        //     */
        //    try
        //    {
        //        DataTable dt = new DataTable();
        //        ResponseModel<SchoolData_modal> response = new ResponseModel<SchoolData_modal>();
        //        using (SqlConnection sqlcon = new SqlConnection(connection))
        //        {
        //            SqlCommand cmd = new SqlCommand("usp_GetSutdentDetailsById", sqlcon);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@IntId", Convert.ToInt32(id));
        //            //sqlcon.Open();
        //            SqlDataAdapter da = new SqlDataAdapter(cmd);
        //            da.Fill(dt);   
        //            //iske liyea modal property aur database column name same to same hone chahiyea tabhi data fill hota hai.
        //            //agar dono same na ho to loop ke through data fill karwate hai.
        //        }
        //        if (dt.Rows.Count > 0) {
        //            SchoolData_modal Item = new SchoolData_modal();
        //            Item.Id = Convert.ToInt32(dt.Rows[0]["id"]);// "Id" column ka value
        //            Item.SchoolName = dt.Rows[0]["schoolname"].ToString();// "Name" column ka value
        //            Item.SchoolAddress = dt.Rows[0]["schooladdress"].ToString();
        //            Item.FacualityAddress = dt.Rows[0]["facuailityaddress"].ToString();
        //            Item.FacualityName = dt.Rows[0]["facuailityname"].ToString();
        //            response.Data = Item;
        //        }
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}


        //Insert data using json file
        public void SaveDataInToJsonFile(SchoolData_modal data)
        {
            try
            {
                string path = @"E:/School Management";
                DirectoryInfo dir = new DirectoryInfo(path);
                dir.Create();
                //string path = @"E:/MVC Basic/SchoolManagement/JsonFiles/SchoolInformation.json";
                //Thsi was the path for crating file in my project

                string path1 = @"E:/School Management/SchoolData.txt";
                // Step 1: Create a list to hold all student records
                List<SchoolData_modal> studentList = new List<SchoolData_modal>();

                // Step 2: Check if the file already exists and has data
                if (File.Exists(path1))
                {
                    string existingData = File.ReadAllText(path1);

                    if (!string.IsNullOrWhiteSpace(existingData))
                    {
                        studentList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<SchoolData_modal>>(existingData);
                    }
                }

                // Step 3: Add the new student data to the list
                studentList.Add(data); // 'data' is the new student object you want to insert

                // Step 4: Serialize the updated list back to JSON
                string updatedJson = Newtonsoft.Json.JsonConvert.SerializeObject(studentList, Newtonsoft.Json.Formatting.Indented);

                // Step 5: Write it back to the file
                File.WriteAllText(path1, updatedJson);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        //show data using json file
        public ResponseModel<List<SchoolData_modal>> GetSchoolDataFromJson()
        {
            
            try
            {
                
                ResponseModel<List<SchoolData_modal>> response = new ResponseModel<List<SchoolData_modal>>();
                //string path = @"E:/MVC Basic/SchoolManagement/JsonFiles/SchoolInformation.json";
                string path1 = @"E:/School Management/SchoolData.txt";


                // Step 1: Create a list to hold all student records
                List<SchoolData_modal> studentList = new List<SchoolData_modal>();

                


                // Step 2: Check if the file already exists and has data
                if (File.Exists(path1))
                {
                    string existingData = File.ReadAllText(path1);

                    if (!string.IsNullOrWhiteSpace(existingData))
                    {
                        studentList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<SchoolData_modal>>(existingData);
                        response.Data = studentList;
                        response.status = true;
                    }
                }

                for (int i = 0; i < studentList.Count; i++)
                {
                    studentList[i].Sr_No = i + 1;
                }

                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //delete data using json files
        public bool DeleteSchoolDataFromJson(int Id)
        {
            try
            {
                List<SchoolData_modal> schooldatalist = new List<SchoolData_modal>();
                string path = @"E:/School Management/SchoolData.txt";
                if (File.Exists(path))
                {
                    string existingdata = File.ReadAllText(path);
                    if (!String.IsNullOrWhiteSpace(existingdata))
                    {
                        schooldatalist = JsonConvert.DeserializeObject<List<SchoolData_modal>>(existingdata);
                    }
                }
                int deleteid = Id;
                var recordToDelete = schooldatalist.FirstOrDefault(x => x.Id == deleteid);
                
                if (recordToDelete != null)
                {
                    schooldatalist.Remove(recordToDelete);
                    string updatedJson = JsonConvert.SerializeObject(schooldatalist, Formatting.Indented);
                    File.WriteAllText(path, updatedJson);
                    return true;
                }
                else
                {
                    return false;
                }
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //updation start....
        //get detailse for set in input field by id.....
        public SchoolData_modal GetJSonfilesToUpdateById(int Id)
        {
            try
            {
                SchoolData_modal schooldata = new SchoolData_modal();
                List<SchoolData_modal> schooldatalist = new List<SchoolData_modal>();
                string path = @"E:/School Management/SchoolData.txt";
                if (File.Exists(path))
                {
                    string existingdata = File.ReadAllText(path);
                    if (!String.IsNullOrWhiteSpace(existingdata))
                    {
                        schooldatalist = JsonConvert.DeserializeObject<List<SchoolData_modal>>(existingdata);
                    }
                }
                 schooldata = schooldatalist.FirstOrDefault(x => x.Id == Id);
                return schooldata;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}