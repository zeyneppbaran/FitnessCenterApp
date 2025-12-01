namespace FitnessCenterApp.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationInMinutes { get; set; }
        public decimal Price { get; set; }
        public int GymCenterId { get; set; } //foreign key
        public GymCenter GymCenter { get; set; }

        //İlişkiler
        public ICollection<Appointment> Appointments { get; set; }
    }
}
