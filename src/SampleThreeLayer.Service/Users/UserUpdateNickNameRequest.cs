using MediatR;

namespace SampleThreeLayer.Service.Users;

public record UserUpdateNickNameRequest(
	string Account,
	string NickName) : IRequest;
