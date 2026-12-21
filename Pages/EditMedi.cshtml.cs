
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Med.Pages
{
    public class EditMediModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public EditMediModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty]
        public int ID { get; set; }

        [BindProperty]
        public string OriginalName { get; set; } = "";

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

        public IActionResult OnGet(int id)
        {
            string? connectionString =
                HttpContext.Session.GetString("MedConnectionString");

            if (string.IsNullOrEmpty(connectionString))
            {
                return RedirectToPage("/Connection");
            }
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                con.Open();

                string query =
                    "SELECT * FROM Medi WHERE ID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ID = Convert.ToInt32(reader["ID"]);

                            Name = reader["Name"].ToString() ?? "";
                            OriginalName = Name;

                            if (reader["DatePurchase"] != DBNull.Value)
                                DatePur = Convert.ToDateTime(
                                    reader["DatePurchase"]);

                            if (reader["CurDate"] != DBNull.Value)
                                CurDate = Convert.ToDateTime(
                                    reader["CurDate"]);

                            if (reader["ExpyDate"] != DBNull.Value)
                                ExpyDate = Convert.ToDateTime(
                                    reader["ExpyDate"]);

                            Price = Convert.ToInt32(reader["QtyofPrice"]);
                        }
                        else
                        {
                            return NotFound();
                        }
                    }
                }
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            string? connectionString =
                HttpContext.Session.GetString("MedConnectionString");

            if (string.IsNullOrEmpty(connectionString))
            {
                return RedirectToPage("/Connection");
            }
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"UPDATE Medi SET
                    ID = @ID,
                    Name = @Name,
                    DatePurchase = @DatePurchase,
                    CurDate = @CurDate,
                    ExpyDate = @ExpyDate,
                    QtyofPrice = @QtyofPrice
                    WHERE ID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", ID);

                    cmd.Parameters.AddWithValue("@Name", Name);

                    cmd.Parameters.AddWithValue("@OriginalName",
                        OriginalName);

                    cmd.Parameters.AddWithValue("@DatePurchase",
                        (object?)DatePur ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@CurDate",
                        (object?)CurDate ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@ExpyDate",
                        (object?)ExpyDate ?? DBNull.Value);

                    cmd.Parameters.AddWithValue("@Price", Price);

                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToPage("/Medin");
        }
    }
}
