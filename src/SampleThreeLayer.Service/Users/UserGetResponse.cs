using SampleThreeLayer.Core.Enums;

namespace SampleThreeLayer.Service.Users;

public record UserGetResponse(
string Account,
UserStatus Status,
string NickName);
