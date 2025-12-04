using MongoDB.Bson;
using MongoDB.Driver;
using SidhiApi.Models;
using SidhiApi.Services.Interfaces;
using System.Text.RegularExpressions;

namespace SidhiApi.Services
{
    public class MongoDbService : IMongoDbService
    {
        private readonly IMongoCollection<Product> _productsCollection;
        private readonly IMongoCollection<Category> _categoriesCollection;
        private readonly IMongoCollection<User> _usersCollection;
        private readonly IMongoCollection<SidhiApi.Models.PasswordResetToken> _passwordResetCollection;
   
        // Constructor now accepts IMongoClient and IConfiguration via DI.
        // This avoids hard-coded connection strings and makes the service testable.
        public MongoDbService(IMongoClient client, IConfiguration config)
        {
            // Use configuration to get database name
            var dbName = config["Mongo:Database"] ?? "ProductDB";
            var database = client.GetDatabase(dbName);

            //It creates collections for products, categories, users, and password reset tokens.
            _productsCollection = database.GetCollection<Product>("Products");
            _categoriesCollection = database.GetCollection<Category>("Categories");
            _usersCollection = database.GetCollection<User>("Users");
            _passwordResetCollection = database.GetCollection<SidhiApi.Models.PasswordResetToken>("PasswordResetTokens");
        }

        // ================= Products =================
        //getallproducts
        public async Task<List<Product>> GetAllProductsAsync(CancellationToken ct = default) =>
            await _productsCollection.Find(_ => true).ToListAsync(ct);
        //getproductbycode
        public async Task<Product?> GetProductByCodeAsync(string productCode, CancellationToken ct = default) =>
            await _productsCollection.Find(p => p.ProductCode == productCode).FirstOrDefaultAsync(ct);

        // Search with server-side filtering + pagination
        //it is used to retrieve products based on a search query with pagination support.
        public async Task<List<Product>> GetProductsAsync(string? query = null, int skip = 0, int limit = 50, CancellationToken ct = default)
        {
            var filter = Builders<Product>.Filter.Empty;
            if (!string.IsNullOrWhiteSpace(query))
            {
                var regex = new BsonRegularExpression(Regex.Escape(query), "i");
                filter = Builders<Product>.Filter.Or(
                    Builders<Product>.Filter.Regex(p => p.ProductName, regex),
                    Builders<Product>.Filter.Regex(p => p.CategoryName, regex),
                    Builders<Product>.Filter.Regex(p => p.ProductCode, regex)
                );
            }

            return await _productsCollection.Find(filter)
                                            .Skip(skip)
                                            .Limit(limit)
                                            .ToListAsync(ct);
        }

        //addproduct
        public async Task AddProductAsync(Product product, CancellationToken ct = default) =>
            await _productsCollection.InsertOneAsync(product, cancellationToken: ct);
        //updateproduct
        public async Task UpdateProductAsync(string code, Product product, CancellationToken ct = default)
        {
            var filter = Builders<Product>.Filter.Eq(p => p.ProductCode, code);
            await _productsCollection.ReplaceOneAsync(filter, product, cancellationToken: ct);
        }

        //deleteproduct
        public async Task DeleteProductAsync(string productCode, CancellationToken ct = default) =>
            await _productsCollection.DeleteOneAsync(p => p.ProductCode == productCode, cancellationToken: ct);

        // ================= Categories =================
        //getcategorybyid
        public async Task<Category?> GetCategoryByIdAsync(string id, CancellationToken ct = default) =>
            await _categoriesCollection.Find(c => c.Id == id).FirstOrDefaultAsync(ct);
        //getallcategories
        public async Task<List<Category>> GetCategoriesAsync(CancellationToken ct = default) =>
            await _categoriesCollection.Find(_ => true).ToListAsync(ct);
        //addcategory
        public async Task AddCategoryAsync(Category category, CancellationToken ct = default) =>
            await _categoriesCollection.InsertOneAsync(category, cancellationToken: ct);
        //updatecategory
        public async Task UpdateCategoryAsync(Category category, CancellationToken ct = default) =>
            await _categoriesCollection.ReplaceOneAsync(c => c.Id == category.Id, category, cancellationToken: ct);
        //deletecategory
        public async Task<bool> DeleteCategoryAsync(string categoryId, CancellationToken ct = default)
        {
            var isUsed = await _productsCollection.Find(p => p.CategoryName == categoryId).AnyAsync(ct);
            if (isUsed) return false;

            await _categoriesCollection.DeleteOneAsync(c => c.Id == categoryId, cancellationToken: ct);
            return true;
        }

        // ================= Users =================
        // Note: Passwords must be hashed before being stored.
        //getallusers
        public async Task<List<User>> GetUsersAsync(CancellationToken ct = default) =>
            await _usersCollection.Find(_ => true).ToListAsync(ct);
      
        //getalluserswithcancellationtoken
        public async Task<List<User>> GetAllUsersAsync(CancellationToken ct = default)
        {
            return await _usersCollection.Find(_ => true).ToListAsync(ct);
        }

        //getuserbyemail
        public async Task<User?> GetUserByEmailAsync(string email, CancellationToken ct = default) =>
            await _usersCollection.Find(u => u.Email == email).FirstOrDefaultAsync(ct);
        //checkifuserexists
        public async Task<bool> IsUserExistsAsync(string email, CancellationToken ct = default) =>
            await _usersCollection.Find(u => u.Email == email).AnyAsync(ct);
        //adduser
        public async Task AddUserAsync(User user, CancellationToken ct = default)
        {
            // Password must be hashed by the authentication layer (AuthService) before insertion.
            await _usersCollection.InsertOneAsync(user, cancellationToken: ct);
        }
        //updateuser
        public async Task UpdateUserAsync(User user, CancellationToken ct = default)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Id, user.Id);
            await _usersCollection.ReplaceOneAsync(filter, user, cancellationToken: ct);
        }
        //updateuserpassword
        public async Task UpdateUserPasswordAsync(string userId, string hashedPassword, CancellationToken ct = default)
        {
            var filter = Builders<User>.Filter.Eq(u => u.Id, userId);
            var update = Builders<User>.Update.Set(u => u.Password, hashedPassword);
            await _usersCollection.UpdateOneAsync(filter, update, cancellationToken: ct);
        }

        // ================= Password Reset Tokens =================
        // Create a new password reset token
        public async Task CreatePasswordResetTokenAsync(SidhiApi.Models.PasswordResetToken token, CancellationToken ct = default)
        {
            // Optionally remove existing tokens for this user
            await _passwordResetCollection.DeleteManyAsync(t => t.UserId == token.UserId, cancellationToken: ct);
            await _passwordResetCollection.InsertOneAsync(token, cancellationToken: ct);
        }
        // Retrieve a valid (not used, not expired) password reset token for a user
        public async Task<SidhiApi.Models.PasswordResetToken?> GetValidPasswordResetTokenAsync(string userId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            return await _passwordResetCollection.Find(t => t.UserId == userId && !t.Used && t.ExpiresAt > now)
                                                .SortByDescending(t => t.CreatedAt)
                                                .FirstOrDefaultAsync(ct);
        }
        // Increment the attempt count for a password reset token
        public async Task IncrementPasswordResetAttemptsAsync(string tokenId, CancellationToken ct = default)
        {
            var filter = Builders<SidhiApi.Models.PasswordResetToken>.Filter.Eq(t => t.Id, tokenId);
            var update = Builders<SidhiApi.Models.PasswordResetToken>.Update.Inc(t => t.Attempts, 1);
            await _passwordResetCollection.UpdateOneAsync(filter, update, cancellationToken: ct);
        }
        // Mark a password reset token as used
        public async Task MarkPasswordResetTokenUsedAsync(string tokenId, CancellationToken ct = default)
        {
            var filter = Builders<SidhiApi.Models.PasswordResetToken>.Filter.Eq(t => t.Id, tokenId);
            var update = Builders<SidhiApi.Models.PasswordResetToken>.Update.Set(t => t.Used, true);
            await _passwordResetCollection.UpdateOneAsync(filter, update, cancellationToken: ct);
        }
        // Prune expired or used password reset tokens
        public async Task PruneExpiredPasswordResetTokensAsync(CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            await _passwordResetCollection.DeleteManyAsync(t => t.ExpiresAt <= now || t.Used == true, cancellationToken: ct);
        }

    }
}
