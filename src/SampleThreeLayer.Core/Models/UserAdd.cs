using SampleThreeLayer.Core.Enums;

namespace SampleThreeLayer.Core.Models;

public record UserAdd(
	string Account,
	string Password,
	UserStatus Status,
	string NickName,
	DateTimeOffset CreatedAt);
