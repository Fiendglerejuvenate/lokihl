// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace StockIndicators.Contracts.Onboarding;

/// <summary>
/// The settings-page onboarding state. The guide itself lives in the frontend (it is
/// locale-bound copy); the database only remembers that the operator dismissed it, so the
/// guide never comes back on another device or after a reinstall.
/// </summary>
public record OnboardingDto(bool Hidden);
