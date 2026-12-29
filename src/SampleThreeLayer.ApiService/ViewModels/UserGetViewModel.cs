using SampleThreeLayer.Core.Enums;

namespace SampleThreeLayer.ApiService.ViewModels;

public record UserGetViewModel(
	string Account,
	UserStatus Status,
	string NickName);
