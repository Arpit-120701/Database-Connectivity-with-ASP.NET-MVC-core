using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

[HttpPost]
public IActionResult Index(IFormCollection fc)
{
    con = @"Data Source=(localdb)\MSSQLLocalDB;
    Initial Catalog=DatabaseCdac;
    Integrated Security=True;
    TrustServerCertificate=True";

    using (SqlConnection db = new SqlConnection(con))
    {
        db.Open();

        string st = @"INSERT INTO student
                      VALUES (@sn, @sm, @da, @fe)";

        using (SqlCommand cm = new SqlCommand(st, db))
        {
            cm.Parameters.AddWithValue("@sn", fc["sn"].ToString());

            cm.Parameters.AddWithValue("@sm", fc["sm"].ToString());

            DateTime dob = DateTime.ParseExact(
                fc["da"].ToString(),
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture
            );

            cm.Parameters.Add("@da", System.Data.SqlDbType.Date).Value = dob;

            cm.Parameters.AddWithValue("@fe", fc["fe"].ToString());

            cm.ExecuteNonQuery();
        }
    }

    ViewBag.msg = "Record Saved Successfully";

    return View();
}