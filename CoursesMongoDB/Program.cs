using CoursesMongoDB.Models;
using CoursesMongoDB.Data;

namespace CoursesMongoDB;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        MongoCRUD db = new MongoCRUD("CourseCatalog");


        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();
       
       //ADD COURSE
        app.MapPost("/course", async (Courses course) =>
        {
            var record = await db.AddCourse("Courses", course);
            return Results.Ok(record);
        });
        

        //GET ALL COURSES
        app.MapGet("/courses", async () =>
        {
            var courses = await db.GetAllCourses("Courses");
            return Results.Ok(courses);
        });

        //GET BY ID 
        app.MapGet("/course/{id}", async (string id) =>
        {
            var course = await db.GetCourseById("Courses", id);

            if (course == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(course);
        });


        //UPDATE COURSE
        app.MapPut("/course/{id}", async (string id, Courses updatedCourse) =>
        {
           var existingCourse = await db.GetCourseById("Courses", id);

            if (existingCourse == null)
            {
                return Results.NotFound();
            }

            updatedCourse.Id = id = existingCourse.Id;

            var result = await db.UpdateCourse("Courses", id, updatedCourse);
            return Results.Ok(result);

        });


        //DELETE COURSE
        app.MapDelete("/course/{id}", async (string id) =>
        {
            var course = await db.DeleteCourse("Courses", id);
            return Results.Ok(course);
        });

        app.Run();
    }
}
