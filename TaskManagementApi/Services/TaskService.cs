using System.Xml.Linq;
using TaskManagementApi.Models;

namespace TaskManagementApi.Services
{
    // ITaskService arayüzünü uyguladığını belirtiyoruz.
    public class TaskService : ITaskService
    {
        // Verileri tutmak için bellek içi bir liste.
        // static olması, tüm uygulama boyunca bu listenin tek bir kopyasının kullanılmasını sağlar (Singleton mantığı).
        private static readonly List<TaskManagementApi.Models.Task> _tasks = new List<TaskManagementApi.Models.Task>();

        // Yeni Task'lara benzersiz ID atamak için bir sayaç.
        private static int _nextId = 1;

        // ------------------------------------
        // 1. GET ALL TASKS
        // ------------------------------------
        public IEnumerable<TaskManagementApi.Models.Task> GetAll()
        {
            // Tüm listeyi döndür.
            return _tasks;
        }

        // ------------------------------------
        // 2. GET TASK BY ID
        // ------------------------------------
        public TaskManagementApi.Models.Task? GetById(int id)
        {
            // LINQ (Language Integrated Query) ile listede arama yapıyoruz.
            // FirstOrDefault(), eşleşen ilk elemanı bulur, yoksa null döner.
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        // ------------------------------------
        // 3. CREATE TASK
        // ------------------------------------
        public TaskManagementApi.Models.Task Create(TaskManagementApi.Models.Task newTask)
        {
            // ID'yi otomatik olarak sayaçtan atıyoruz.
            newTask.Id = _nextId++;

            // Oluşturulma tarihini (CreatedAt) zaten modelin constructor'ı atamıştı.

            // Listeye ekle.
            _tasks.Add(newTask);

            // Oluşturulan task nesnesini döndür (ID'si atanmış haliyle).
            return newTask;
        }

        // ------------------------------------
        // 4. UPDATE TASK
        // ------------------------------------
        public bool Update(TaskManagementApi.Models.Task updatedTask)
        {
            // Mevcut task'ı ID'sine göre listede bul.
            var existingTask = GetById(updatedTask.Id);

            if (existingTask == null)
            {
                return false; // Bulunamadı, güncelleme başarısız.
            }

            // Mevcut task'ın özelliklerini güncel task'ın özellikleriyle değiştir.
            existingTask.Title = updatedTask.Title;
            existingTask.Description = updatedTask.Description;
            existingTask.IsCompleted = updatedTask.IsCompleted;

            // Not: CreatedAt alanı güncellenmez.

            return true; // Başarılı.
        }

        // ------------------------------------
        // 5. DELETE TASK
        // ------------------------------------
        public bool Delete(int id)
        {
            // Silinecek task'ı ID'ye göre listede bul.
            var taskToDelete = GetById(id);

            if (taskToDelete == null)
            {
                return false; // Bulunamadı, silme başarısız.
            }

            // Task'ı listeden kaldır.
            _tasks.Remove(taskToDelete);

            return true; // Başarılı.
        }
    }
}