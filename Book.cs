using System;

/*
Q1: Why did the property "Id" become a Primary Key without any explicit configuration?
Because Entity Framework Core follows a convention where a property named "Id" 
or "<ClassName>Id" is automatically recognized as the Primary Key.

Q2: Why is "Country" nullable in the database while "Price" is not?
Because Country is declared as string? which means it is nullable,
while Price is decimal (non-nullable value type), so EF Core creates it as NOT NULL.
*/

namespace BookstoreSystem.Models
{
    public class Book
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        public decimal Price { get; set; }

        public DateTime? PublishedDate { get; set; }
    }
}