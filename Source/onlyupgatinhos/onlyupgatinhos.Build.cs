// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class onlyupgatinhos : ModuleRules
{
	public onlyupgatinhos(ReadOnlyTargetRules Target) : base(Target)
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
			"onlyupgatinhos",
			"onlyupgatinhos/Variant_Platforming",
			"onlyupgatinhos/Variant_Platforming/Animation",
			"onlyupgatinhos/Variant_Combat",
			"onlyupgatinhos/Variant_Combat/AI",
			"onlyupgatinhos/Variant_Combat/Animation",
			"onlyupgatinhos/Variant_Combat/Gameplay",
			"onlyupgatinhos/Variant_Combat/Interfaces",
			"onlyupgatinhos/Variant_Combat/UI",
			"onlyupgatinhos/Variant_SideScrolling",
			"onlyupgatinhos/Variant_SideScrolling/AI",
			"onlyupgatinhos/Variant_SideScrolling/Gameplay",
			"onlyupgatinhos/Variant_SideScrolling/Interfaces",
			"onlyupgatinhos/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
