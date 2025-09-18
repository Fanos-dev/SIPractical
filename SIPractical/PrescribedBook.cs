using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SIPractical
{
    //Has two new attributes Course and University
    public class PrescribedBook : Book2
    {
        public string Course { get; set; }
        public string University { get; set; }

        //Constructor for PrescribedBook
        public PrescribedBook(int id, string title, string type, decimal cost, int qoh, string course, string university)
            : base(id, title, type, cost, qoh)
        {
            Course = course;
            University = university;
        }

        //Default Constructor
        public PrescribedBook()
        {
        }

        //Override ShowBookDetails to include Course and University
        public override void ShowBookDetails()
        {
            //Print with formatting spaces
            Console.WriteLine($"{ID,-5} {Title,-30} {Type,-15} {Cost,-10} {QOH,-5} {Course,-20} {University,-20}");
        }
    }
}