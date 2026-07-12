using LegalFlow.Core.Features.AI.Qdrant.Commands.Models;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Handlers;

/*model AI :
 * text-embedding-3-large (size = 3072)
 * text-embedding-3-small (size = 1536)
 */
public class QdrantClientCommandHandler :
    ResponseHandler,
    IRequestHandler<CreateCollectionCommand, Response<string>>,
    IRequestHandler<CreateCollectionIfNotExistsCommand, Response<string>>,
    IRequestHandler<DeleteCollectionCommand, Response<string>>,
    IRequestHandler<UpsertCommand, Response<string>>
{
    #region Fileds
    private readonly QdrantClient _client;
    private readonly IRepositoryManager _repositoryManager;

    // for text-embedding-3-small
    private const ulong VectorSize = 1536;

    // for text-embedding-3-large
    //private const ulong VectorSize = 3072;

    #endregion
    #region Constructors
    public QdrantClientCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        QdrantClient client,
        IRepositoryManager repositoryManager) : base(stringLocalizer)
    {
        _client = client;
        _repositoryManager = repositoryManager;
    }
    #endregion
    #region Handle Functions

    public async Task<Response<string>> Handle(CreateCollectionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await _client.CreateCollectionAsync(
          request.CollectionName,
           new VectorParams
           {
               Size = VectorSize,
               Distance = Distance.Cosine
           });

            return Success<string>(null, null, "Success Creating Collection");
        }
        catch (Exception)
        {
            return BadRequest<string>("Fail Creating Collection");

        }
    }

    public async Task<Response<string>> Handle(CreateCollectionIfNotExistsCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var collections = await _client.ListCollectionsAsync();
            if (collections.Any(c => c == request.CollectionName))
                return BadRequest<string>("This Collection Is Exist Before");

            await _client.CreateCollectionAsync(request.CollectionName, new VectorParams
            {
                Size = VectorSize,
                Distance = Distance.Cosine
            });

            return Success<string>(null, null, "Success Creating Collection");
        }
        catch (Exception)
        {
            return BadRequest<string>("Fail Creating Collection");

        }
    }

    public async Task<Response<string>> Handle(DeleteCollectionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var collections = await _client.ListCollectionsAsync();
            if (!collections.Any(c => c == request.CollectionName))
                return BadRequest<string>("This Collection Is Not Exist");

            await _client.DeleteCollectionAsync(request.CollectionName);

            return Success<string>(null, null, "Success Delete Collection");
        }
        catch (Exception)
        {
            return BadRequest<string>("Fail Delete Collection");

        }
    }

    public async Task<Response<string>> Handle(UpsertCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var pointStruct = new PointStruct
            {
                Id = request.Point.Id,
                Vectors = request.Point.Vector
            };

            foreach (var item in request.Point.Payload)
            {
                pointStruct.Payload.Add(item.Key, item.Value.ToString()!);
            }

            await _client.UpsertAsync(
                collectionName: request.CollectionName,
                points: new List<PointStruct>
                {
                    pointStruct
                });
            return Success<string>(null, null, "Success Update/Insert Vectors");
        }
        catch (Exception)
        {
            return BadRequest<string>("Fail Update/Insert Vectors");

        }
    }





    #endregion
}