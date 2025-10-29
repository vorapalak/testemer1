using Mas.Common.Configuration.Interface;
using Mas.Common.Database.Client;
using Mas.Common.Database.Interface;
using Mas.Common.Database.Model;
using Mas.Common.Guard;
using MongoDB.Driver;
using Polly;
using Polly.Retry;
using System.Linq.Expressions;

namespace Mas.Common.Database.Repository
{
    /// <summary>
    /// Provides a generic repository implementation for MongoDB operations on entities of type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The entity type, derived from <see cref="Entity"/>.</typeparam>
    public partial class MongoDbRepository<T> : IMongoDbRepository<T> where T : Entity
    {
        /// <summary>
        /// The MongoDB client connection.
        /// </summary>
        private readonly MongoDbClientConnection _mongoDbClient;

        /// <summary>
        /// The database configuration.
        /// </summary>
        private readonly IDbConfiguration _dbConfiguration;

        /// <summary>
        /// The MongoDB collection for the entity type <typeparamref name="T"/>.
        /// </summary>
        private readonly IMongoCollection<T> _collection;

        /// <summary>
        /// Initializes a new instance of the <see cref="MongoDbRepository{T}"/> class using the specified database client factory.
        /// </summary>
        /// <param name="dbClientFactory">The database client factory used to create the MongoDB client and configuration.</param>
        public MongoDbRepository(IDbClientFactory dbClientFactory)
        {
            Verify.If.Null(dbClientFactory, nameof(dbClientFactory), "Client factory cannot be empty.");

            _mongoDbClient = new MongoDbClientConnection(dbClientFactory);
            _dbConfiguration = dbClientFactory.GetDbConfiguration;
            _collection = GetMongoCollection<T>();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            using var cursor = await _collection.FindAsync(_ => true);
            return await cursor.ToListAsync();
        }

        /// <inheritdoc/>
        public T InsertRecordAsync(T entity)
        {
            Verify.If.Null(entity);

            RetryPolicy.Execute(() =>
            {
                _collection.InsertOneAsync(entity);
            });

            return entity;
        }

        /// <inheritdoc/>
        public async Task UpdateRecordAsync(T entity)
        {
            Verify.If.Null(entity);

            var builder = Builders<T>.Filter;

            FilterDefinition<T> filter = builder.Eq("_id", entity.Id);

            var result = await RetryPolicyAsync.ExecuteAsync(async () =>
            {
                using var cursor = await _collection.FindAsync(filter);
                return await cursor.FirstOrDefaultAsync().ConfigureAwait(false);
            });

            if (result == null)
            {
                await RetryPolicyAsync.ExecuteAsync(async () =>
                {
                    await _collection.InsertOneAsync(entity).ConfigureAwait(false);
                });
            }
            else
            {
                var options = new FindOneAndReplaceOptions<T>
                {
                    ReturnDocument = ReturnDocument.After // return the updated document
                };
                await RetryPolicyAsync.ExecuteAsync(async () =>
                {
                    await _collection.FindOneAndReplaceAsync<T>(filter, entity, options).ConfigureAwait(false);
                });
            }
        }

        /// <inheritdoc/>
        public void DeleteAsync(T entity)
        {
            Verify.If.Null(entity);

            RetryPolicy.Execute(() =>
            {
                _collection.DeleteOneAsync(x => x.Id == entity.Id);
            });
        }

        /// <inheritdoc/>
        public async Task<T> ReadDocumentAsync(Expression<Func<T, bool>> predicate)
        {
            var result = await RetryPolicyAsync.ExecuteAsync(async () =>
            {
                using var cursor = await _collection.FindAsync(predicate);
                return await cursor.FirstOrDefaultAsync();
            }).ConfigureAwait(false);

            return result;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<T>> ReadDocumentsAsync(Expression<Func<T, bool>> predicate)
        {
            var result = await RetryPolicyAsync.ExecuteAsync(async () =>
            {
                using var cursor = await _collection.FindAsync(predicate);
                return await cursor.ToListAsync();

            }).ConfigureAwait(false);

            return result;
        }
    }

    /// <summary>
    /// To resolve code smell S1200.
    /// </summary>
    /// <typeparam name="T">The entity type, derived from <see cref="Entity"/>.</typeparam>
    public partial class MongoDbRepository<T>
    {
        /// <inheritdoc/>
        public void DeleteRecordWithShardKeyAsync(T entity, string shardKey, string shardValue)
        {
            Verify.If.Null(entity);

            var builder = Builders<T>.Filter;

            FilterDefinition<T> filter = builder.Eq("_id", entity.Id) & builder.Eq(shardKey, shardValue);

            RetryPolicy.Execute(async () =>
            {
                await _collection.FindOneAndDeleteAsync<T>(filter);
            });
        }

        /// <inheritdoc/>
        public async Task UpdateRecordWithShardKeyAsync(T entity, string shardKey, string shardValue)
        {
            Verify.If.Null(entity);

            var builder = Builders<T>.Filter;

            FilterDefinition<T> filter = builder.Eq("_id", entity.Id) & builder.Eq(shardKey, shardValue);

            var result = await RetryPolicyAsync.ExecuteAsync(async () =>
            {
                using var cursor = await _collection.FindAsync(filter);
                return await cursor.FirstOrDefaultAsync().ConfigureAwait(false);
            });

            if (result == null)
            {
                await RetryPolicyAsync.ExecuteAsync(async () =>
                {
                    await _collection.InsertOneAsync(entity).ConfigureAwait(false);
                });
            }
            else
            {
                await RetryPolicyAsync.ExecuteAsync(async () =>
                {
                    await _collection.FindOneAndReplaceAsync<T>(filter, entity).ConfigureAwait(false);
                });
            }
        }

        private const int _retryCount = 3;
        private const int _retryAttempt = 3;

        private IMongoCollection<TEntity> GetMongoCollection<TEntity>() where TEntity : Entity
        {
            var database = _mongoDbClient.Client.GetDatabase(_dbConfiguration.DatabaseName);

            if (string.IsNullOrEmpty(_dbConfiguration.CollectionName) && (_dbConfiguration.CollectionNames?.Length != 0))
            {
                var collectionName = string.Empty;
                MasMongoDbCollectionAttribute? attribute = Attribute.GetCustomAttribute(typeof(TEntity), typeof(MasMongoDbCollectionAttribute))
                    as MasMongoDbCollectionAttribute;

                if (attribute != null)
                {
                    collectionName = attribute.Name;
                }

                // mandating the use of atrribute level mapping instead of class Name.
                // This helps use custom name for the class compared to the actual collection

                if (!_dbConfiguration.CollectionNames!.ToList().Contains(collectionName))
                {
                    throw new InvalidOperationException($"Collection {collectionName} missing in the CollectionNames list");
                }
                var collection = database.GetCollection<TEntity>(collectionName);
                return collection;
            }
            else
            {
                var collection = database.GetCollection<TEntity>(_dbConfiguration.CollectionName);
                return collection;
            }
        }

        private static RetryPolicy RetryPolicy =>
             Policy.Handle<Exception>()
                .WaitAndRetry(_retryCount, attempt => TimeSpan.FromSeconds(Math.Pow(_retryAttempt, attempt)));

        private static AsyncRetryPolicy RetryPolicyAsync =>
            Policy.Handle<Exception>()
              .WaitAndRetryAsync(_retryCount, attempt => TimeSpan.FromSeconds(Math.Pow(_retryAttempt, attempt)));
    }
}
