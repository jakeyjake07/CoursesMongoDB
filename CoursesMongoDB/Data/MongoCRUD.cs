using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CoursesMongoDB.Models;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace CoursesMongoDB.Data
{
    public class MongoCRUD
    {
        private IMongoDatabase db;
        
        public MongoCRUD(string databaseName)
        {
            var client = new MongoClient("mongodb://localhost:27017");
            db = client.GetDatabase(databaseName);
        }


        //ADD COURSE
        public async Task<Courses> AddCourse(string collectionToUse, Courses course)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            await collection.InsertOneAsync(course);
            return course;
        }


        //GET ALL COURSES
        public async Task<List<Courses>> GetAllCourses(string collectionToUse)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            var courses = await collection.AsQueryable().ToListAsync();
            return courses;
        }

        //GET BY ID
        public async Task<Courses> GetCourseById(string collectionToUse, string id)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            var course = await collection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return course;
        }

        //UPDATE COURSE
        public async Task<Courses> UpdateCourse(string collectionToUse, string id, Courses updatedCourse)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            
            updatedCourse.Id = id;
            var result = await collection.ReplaceOneAsync(x => x.Id == id, updatedCourse);

            if (result.MatchedCount == 0)
            {
                return null;
            }

            return updatedCourse;

        }

        //DELETE COURSE
        public async Task<string> DeleteCourse(string collectionToUse, string id)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            await collection.DeleteOneAsync(x => x.Id == id);
            return "Course Deleted";
        }

    }




}
