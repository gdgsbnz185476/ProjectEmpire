// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class ProjectEmpire : ModuleRules
{
	public ProjectEmpire(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"ProjectEmpire",
			"ProjectEmpire/Variant_Platforming",
			"ProjectEmpire/Variant_Platforming/Animation",
			"ProjectEmpire/Variant_Combat",
			"ProjectEmpire/Variant_Combat/AI",
			"ProjectEmpire/Variant_Combat/Animation",
			"ProjectEmpire/Variant_Combat/Gameplay",
			"ProjectEmpire/Variant_Combat/Interfaces",
			"ProjectEmpire/Variant_Combat/UI",
			"ProjectEmpire/Variant_SideScrolling",
			"ProjectEmpire/Variant_SideScrolling/AI",
			"ProjectEmpire/Variant_SideScrolling/Gameplay",
			"ProjectEmpire/Variant_SideScrolling/Interfaces",
			"ProjectEmpire/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
