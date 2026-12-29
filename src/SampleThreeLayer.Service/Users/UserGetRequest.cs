using MediatR;

namespace SampleThreeLayer.Service.Users;

public record UserGetRequest(
	string Account) : IRequest<UserGetResponse?>;
