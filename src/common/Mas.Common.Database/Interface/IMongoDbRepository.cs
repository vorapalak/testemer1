using Mas.Common.Database.Model;
using System.Linq.Expressions;

namespace Mas.Common.Database.Interface
{
    /// <summary>
    /// Defines a generic repository interface for MongoDB operations on entities of type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The entity type, derived from <see cref="Entity"/>.</typeparam>
    public interface IMongoDbRepository<T> where T : Entity
    {
        /// <summary>
        /// Asynchronously retrieves all documents of type <typeparamref name="T"/> from the collection.
        /// </summary>
        /// <returns>A task representing the asynchronous operation, containing an enumerable of all entities.</returns>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Inserts a new document of type <typeparamref name="T"/> into the collection.
        /// </summary>
        /// <param name="entity">The entity to insert.</param>
        /// <returns>The inserted entity.</returns>
        T InsertRecordAsync(T entity);

        /// <summary>
        /// Asynchronously updates an existing document of type <typeparamref name="T"/> in the collection.
        /// </summary>
        /// <param name="entity">The entity with updated values.</param>
        Task UpdateRecordAsync(T entity);

        /// <summary>
        /// Deletes a document of type <typeparamref name="T"/> from the collection.
        /// </summary>
        /// <param name="entity">The entity to delete.</param>
        void DeleteAsync(T entity);

        /// <summary>
        /// Asynchronously reads a single document matching the specified predicate.
        /// </summary>
        /// <param name="predicate">The filter expression to match the document.</param>
        /// <returns>A task representing the asynchronous operation, containing the matched entity or null.</returns>
        Task<T> ReadDocumentAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Asynchronously reads all documents matching the specified predicate.
        /// </summary>
        /// <param name="predicate">The filter expression to match documents.</param>
        /// <returns>A task representing the asynchronous operation, containing an enumerable of matched entities.</returns>
        Task<IEnumerable<T>> ReadDocumentsAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Deletes a document using a shard key and value for sharded collections.
        /// </summary>
        /// <param name="entity">The entity to delete.</param>
        /// <param name="shardKey">The name of the shard key field.</param>
        /// <param name="shardValue">The value of the shard key.</param>
        void DeleteRecordWithShardKeyAsync(T entity, string shardKey, string shardValue);

        /// <summary>
        /// Asynchronously updates a document using a shard key and value for sharded collections.
        /// </summary>
        /// <param name="entity">The entity with updated values.</param>
        /// <param name="shardKey">The name of the shard key field.</param>
        /// <param name="shardValue">The value of the shard key.</param>
        Task UpdateRecordWithShardKeyAsync(T entity, string shardKey, string shardValue);
    }
}
