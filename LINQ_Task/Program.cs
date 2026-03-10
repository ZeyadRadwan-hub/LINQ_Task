namespace LINQ_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Author> authors = new List<Author>() {

                new Author { Id = 1, Name = "Liam Carter" },
                new Author { Id = 2, Name = "Noah Bennett" },
                new Author { Id = 3, Name = "Oliver Hayes" },
                new Author { Id = 4, Name = "Elijah Brooks" },
                new Author { Id = 5, Name = "James Foster" },
                new Author { Id = 6, Name = "Lucas Reed" },
                new Author { Id = 7, Name = "Henry Coleman" },
                new Author { Id = 8, Name = "Alexander Price" },
                new Author { Id = 9, Name = "Daniel Morgan" },
                new Author { Id = 10, Name = "Matthew Hayes" },
                new Author { Id = 11, Name = "Samuel Ward" },
                new Author { Id = 12, Name = "David Perry" },
                new Author { Id = 13, Name = "Joseph Griffin" },
                new Author { Id = 14, Name = "Andrew Ross" },
                new Author { Id = 15, Name = "Nathan Cooper" }

            };

            List<Book> books = new List<Book>()
            {
                new Book { Id = 1, Title = "Silent Valley", Pages = 320, AuthorId = 1 },
                new Book { Id = 2, Title = "Hidden Storm", Pages = 250, AuthorId = 2 },
                new Book { Id = 3, Title = "Dark Horizon", Pages = 410, AuthorId = 3 },
                new Book { Id = 4, Title = "Golden River", Pages = 280, AuthorId = 4 },
                new Book { Id = 5, Title = "Lost Kingdom", Pages = 350, AuthorId = 5 },

                new Book { Id = 6, Title = "Broken Wings", Pages = 220, AuthorId = 6 },
                new Book { Id = 7, Title = "Shadow City", Pages = 300, AuthorId = 7 },
                new Book { Id = 8, Title = "Crystal Sky", Pages = 270, AuthorId = 8 },
                new Book { Id = 9, Title = "Frozen Path", Pages = 390, AuthorId = 9 },
                new Book { Id = 10, Title = "Burning Night", Pages = 340, AuthorId = 10 },

                new Book { Id = 11, Title = "Silver Mountain", Pages = 360, AuthorId = 11 },
                new Book { Id = 12, Title = "Echoes of Time", Pages = 310, AuthorId = 12 },
                new Book { Id = 13, Title = "Hidden Empire", Pages = 430, AuthorId = 13 },
                new Book { Id = 14, Title = "Fallen Crown", Pages = 290, AuthorId = 14 },
                new Book { Id = 15, Title = "Storm Riders", Pages = 260, AuthorId = 15 },

                new Book { Id = 16, Title = "Black Ocean", Pages = 370, AuthorId = 1 },
                new Book { Id = 17, Title = "Rising Flame", Pages = 280, AuthorId = 2 },
                new Book { Id = 18, Title = "Lost Memories", Pages = 240, AuthorId = 3 },
                new Book { Id = 19, Title = "Secret Island", Pages = 330, AuthorId = 4 },
                new Book { Id = 20, Title = "Endless Road", Pages = 300, AuthorId = 5 },

                new Book { Id = 21, Title = "Midnight Sun", Pages = 420, AuthorId = 6 },
                new Book { Id = 22, Title = "Ghost Village", Pages = 210, AuthorId = 7 },
                new Book { Id = 23, Title = "Iron Fortress", Pages = 380, AuthorId = 8 },
                new Book { Id = 24, Title = "Shattered Moon", Pages = 295, AuthorId = 9 },
                new Book { Id = 25, Title = "Golden Empire", Pages = 410, AuthorId = 10 },

                new Book { Id = 26, Title = "Ancient Code", Pages = 260, AuthorId = 11 },
                new Book { Id = 27, Title = "Lost Civilization", Pages = 390, AuthorId = 12 },
                new Book { Id = 28, Title = "Hidden World", Pages = 340, AuthorId = 13 },
                new Book { Id = 29, Title = "Storm Legacy", Pages = 305, AuthorId = 14 },
                new Book { Id = 30, Title = "Final Destiny", Pages = 195, AuthorId = 15 }
            };

            //var q1 = books.Where(p => p.Pages > 300);
            //foreach (var Q1 in q1)
            //{
            //    Console.WriteLine(Q1);
            //}

            //var q2 = books.Where(Auth => Auth.AuthorId == 1);
            //foreach (var Q2 in q2)
            //{
            //    Console.WriteLine(Q2);
            //}

            //var q3 = books.Where(p => p.Pages >= 200 && p.Pages <= 350);
            //foreach (var Q3 in q3)
            //{
            //    Console.WriteLine(Q3);
            //}

            //var q4 = books.Where(tit => tit.Title.StartsWith("P"));
            //foreach (var Q4 in q4)
            //{
            //    Console.WriteLine(Q4);
            //}

            //var q5 = books.Where(t => t.Title!=string.Empty);
            //foreach (var Q5 in q5)
            //{
            //    Console.WriteLine("Book ID: "+Q5.Id+" "+" Tilte: "+Q5.Title);
            //}


            //var q6 = books.Where(t_p=>t_p.Pages!=0 && t_p.Title!=string.Empty);
            //foreach (var Q6 in q6)
            //{
            //    Console.WriteLine("Book ID: " + Q6.Id + " , " + " Tilte: " + Q6.Title +" , "+"Pages:"+Q6.Pages);
            //}

            //var q7 = authors.Where(au=>au.Name!=string.Empty);
            //foreach (var Q7 in q7)
            //{
            //    Console.WriteLine("ID"+" "+ Q7.Id+" "+Q7.Name);
            //}


            //var q8 = books.Where(p => p.Pages > 300).FirstOrDefault();
            //Console.WriteLine(q8);

            //var q9 = books.Where(x => x.AuthorId == 2).FirstOrDefault();
            //if (q9 != null)
            //{
            //    Console.WriteLine(q9);
            //}
            //else
            //{
            //    Console.WriteLine("Null");
            //}

            //var q10 = authors.SingleOrDefault(a => a.Id == 3);
            //Console.WriteLine(q10);


            //var q11 = books.SingleOrDefault(b => b.Title == "Utopia");
            //Console.WriteLine(q11);


            //var q12 = books.OrderBy(p => p.Pages);
            //foreach (var Q12 in q12)
            //{
            //    Console.WriteLine(Q12);
            //}


            //var q13 = books.OrderByDescending(t => t.Title);
            //foreach (var Q13 in q13)
            //{
            //    Console.WriteLine(Q13);
            //}


            //var q14 = books.OrderBy(a => a.AuthorId).ThenBy(p => p.Pages);
            //foreach (var Q14 in q14)
            //{
            //    Console.WriteLine(Q14);
            //}


            //var q15 = books.Count();
            //Console.WriteLine(q15);


            //var q16 = books.Average(p => p.Pages);
            //Console.WriteLine(q16);


            //var q17 = books.Max(p => p.Pages);
            //Console.WriteLine(q17);


            //var q18 = books.Any(p => p.Pages > 400);
            //Console.WriteLine(q18);


            //var q19 = books.All(p => p.Pages > 100);
            //Console.WriteLine(q19);


            //var q20 = books.Select(t => t.Title).ToList();
            //Console.WriteLine(q20.Contains("Utopia"));


            //var q21 = books.Join(authors,
            //    b => b.AuthorId,
            //    a => a.Id,
            //    (b, a) => new
            //    {
            //        b.Title,
            //        a.Name
            //    });

            //foreach (var Q21 in q21)
            //{
            //    Console.WriteLine(Q21);
            //}


            //var q22 = books.Join(authors,
            //    b => b.AuthorId,
            //    a => a.Id,
            //    (b, a) => new
            //    {
            //        a.Name,
            //        b.Title,
            //        b.Pages
            //    });

            //foreach (var Q22 in q22)
            //{
            //    Console.WriteLine(Q22);
            //}


            //var q23 = books.GroupBy(a => a.AuthorId);

            //foreach (var Q23 in q23)
            //{
            //    Console.WriteLine("AuthorId " + Q23.Key + " Count " + Q23.Count());
            //}


            //var q24 = books.GroupBy(a => a.AuthorId);

            //foreach (var Q24 in q24)
            //{
            //    Console.WriteLine("AuthorId " + Q24.Key);

            //    foreach (var b in Q24)
            //    {
            //        Console.WriteLine(b.Title);
            //    }
            //}


            //var q25 = books.Take(3);

            //foreach (var Q25 in q25)
            //{
            //    Console.WriteLine(Q25);
            //}


            //var q26 = books.Skip(2);

            //foreach (var Q26 in q26)
            //{
            //    Console.WriteLine(Q26);
            //}


            //var q27 = books.Skip(2).Take(3);

            //foreach (var Q27 in q27)
            //{
            //    Console.WriteLine(Q27);
            //}


            //var q28 = books.TakeWhile(p => p.Pages < 300);

            //foreach (var Q28 in q28)
            //{
            //    Console.WriteLine(Q28);
            //}


            //var q29 = books.SkipWhile(p => p.Pages < 250);

            //foreach (var Q29 in q29)
            //{
            //    Console.WriteLine(Q29);
            //}


            //var q30 = books.Chunk(2);

            //foreach (var Q30 in q30)
            //{
            //    foreach (var b in Q30)
            //    {
            //        Console.WriteLine(b);
            //    }
            //}


            //var q31 = books.Select(a => a.AuthorId).Distinct();

            //foreach (var Q31 in q31)
            //{
            //    Console.WriteLine(Q31);
            //}


            var list1 = books.Take(5).Select(t => t.Title);
            var list2 = books.Skip(5).Take(5).Select(t => t.Title);


            //var q32 = list1.Union(list2);

            //foreach (var Q32 in q32)
            //{
            //    Console.WriteLine(Q32);
            //}


            //var q33 = list1.Intersect(list2);

            //foreach (var Q33 in q33)
            //{
            //    Console.WriteLine(Q33);
            //}


            //var q34 = list1.Except(list2);

            //foreach (var Q34 in q34)
            //{
            //    Console.WriteLine(Q34);
            //}
        }
    }
}