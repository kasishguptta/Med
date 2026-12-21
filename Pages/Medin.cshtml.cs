
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Med.Pages
{
    public class MedinModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public MedinModel(IConfiguration configuration)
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

        public DataTable Medi { get; set; } = new DataTable();

        public void OnGet()
        {
            string? connectionString =
                HttpContext.Session.GetString("MedConnectionString");

            if (string.IsNullOrEmpty(connectionString))
            {
                return;
            }
            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT * FROM Medi ORDER BY ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(Medi);
                    }
                }
            }
        }

        public IActionResult OnPostDelete(int id)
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
                    "DELETE FROM Medi WHERE ID = @ID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ID", id);

                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToPage("/Medin");
        }
    }
}
