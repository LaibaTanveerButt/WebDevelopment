using Microsoft.Win32.SafeHandles;
using Microsoft.Data.SqlClient;

namespace Web_Homework_04.Models.Repository
{
    public class EventRepository
    {
        private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=MyDB;Trusted_Connection=True;TrustServerCertificate=True";
        
        public void AddEvent(Event eventData)
        {

            string query = "Insert Into Events(Title,Category,Date,Venue) Values(@Title,@Category,@Date,@Venue)";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            SqlCommand cmd = new SqlCommand(query,conn);

            SqlParameter titleParameter = new SqlParameter("@Title",eventData.Title);
            cmd.Parameters.Add(titleParameter);

            SqlParameter categoryParameter = new SqlParameter("@Category", eventData.Category);
            cmd.Parameters.Add(categoryParameter);

            SqlParameter datetimeParameter = new SqlParameter("@Date", eventData.Date);
            cmd.Parameters.Add(datetimeParameter);

            SqlParameter venueParameter = new SqlParameter("@Venue", eventData.Venue);
            cmd.Parameters.Add(venueParameter);

            cmd.ExecuteNonQuery();

            conn.Close();
            
        }

        public List<Event> GetAllEvents()
        {
            List<Event> eventList = new List<Event>();

            string query = "Select *  From  Events";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Event newEvent = new Event();
                newEvent.Id = Convert.ToInt32(dr["Id"]);
                newEvent.Title = Convert.ToString(dr["Title"]);
                newEvent.Category = Convert.ToString(dr["Category"]);
                newEvent.Date = Convert.ToDateTime(dr["Date"]);
                newEvent.Venue = Convert.ToString(dr["Venue"]);

                eventList.Add(newEvent);
            }
            conn.Close();
            return eventList;
        }
    }
}
