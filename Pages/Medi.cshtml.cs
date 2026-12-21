
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Med.Pages
{
    public class MediModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public MediModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public int ID { get; set; }

        [BindProperty]
        public string Name { get; set; } = "";

        [BindProperty]
        public DateTime? DatePur { get; set; }

        [BindProperty]
        public DateTime? CurDate { get; set; }

        [BindProperty]
        public DateTime? ExpyDate { get; set; }

        [BindProperty]
        public int Price { get; set; }

        public string Message { get; set; } = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            string? connectionString =
                HttpContext.Session.GetString("MedConnectionString");

            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"INSERT INTO Medi
                        (ID, Name, DatePurchase, CurDate, ExpyDate, QtyofPrice)
                        VALUES
                        (@ID, @Name, @DatePurchase, @CurDate, @ExpyDate, @QtyofPrice)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", ID);

                        cmd.Parameters.AddWithValue("@Name", Name);

                        cmd.Parameters.AddWithValue("@DatePurchase",
                            (object?)DatePur ?? DBNull.Value);

                        cmd.Parameters.AddWithValue("@CurDate",
                            (object?)CurDate ?? DBNull.Value);

                        cmd.Parameters.AddWithValue("@ExpyDate",
                            (object?)ExpyDate ?? DBNull.Value);

                        cmd.Parameters.AddWithValue("@QtyofPrice", Price);

                        cmd.ExecuteNonQuery();

                        Message = "Medicine Saved Successfully!";
                    }
                }
            }
            catch (Exception ex)
            {
                Message = "Error: " + ex.Message;
            }
        }
    }
}
