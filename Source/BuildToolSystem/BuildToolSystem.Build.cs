using UnrealBuildTool;

public class BuildToolSystem : ModuleRules {
    public BuildToolSystem(ReadOnlyTargetRules target) : base(target) {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        CppCompileWarningSettings.UnreachableCodeWarningLevel = WarningLevel.Warning;
        CppCompileWarningSettings.ImplicitIntConversionWarningLevel = WarningLevel.Warning;

        PublicDependencyModuleNames.AddRange([
            "Core",
        ]);

        PrivateDependencyModuleNames.AddRange([
            "CoreUObject", "Engine",
            "Slate", "SlateCore", "UMG",
            "InputCore",
            "DeveloperSettings",

            "BlueprintUtilities",
            "CoreGameUI",
        ]);
    }
}
