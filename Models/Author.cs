using System.ComponentModel.DataAnnotations;

namespace Ene_Andreea_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        [Display(Name = "Full Name")]
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }

        // Navigation property - o colectie de carti scrise de autor (un autor poate avea mai multe carti)
        public ICollection<Book>? Books { get; set; }
    }
}
