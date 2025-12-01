namespace FitnessCenterApp.Models
{
    public class GymCenter
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public TimeSpan OpeningTime { get; set; }
        public TimeSpan ClosingTime { get; set; }

        //İlişkiler
        public ICollection<Trainer> Trainers { get; set; }
        public ICollection<Service> Services { get; set; }

    }
}
