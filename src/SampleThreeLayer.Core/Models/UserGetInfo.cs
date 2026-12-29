using SampleThreeLayer.Core.Enums;

namespace SampleThreeLayer.Core.Models;

public record UserGetInfo(
	string Id,
	string Account,
	string Password,
	UserStatus Status,
	string NickName);
