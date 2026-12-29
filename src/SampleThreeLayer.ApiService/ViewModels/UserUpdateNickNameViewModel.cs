using System.ComponentModel.DataAnnotations;

namespace SampleThreeLayer.ApiService.ViewModels;

public record UserUpdateNickNameViewModel
{
	[Required]
	public string NickName { get; init; } = default!;
}
