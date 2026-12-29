using MediatR;

namespace SampleThreeLayer.Service.Users;

public record UserAddRequest(
	string Account,
	string Password,
	string NickName) : IRequest;
