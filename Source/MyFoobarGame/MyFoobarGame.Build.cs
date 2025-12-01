// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class MyFoobarGame : ModuleRules
{
	public MyFoobarGame(ReadOnlyTargetRules Target) : base(Target)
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
			"MyFoobarGame",
			"MyFoobarGame/Variant_Platforming",
			"MyFoobarGame/Variant_Platforming/Animation",
			"MyFoobarGame/Variant_Combat",
			"MyFoobarGame/Variant_Combat/AI",
			"MyFoobarGame/Variant_Combat/Animation",
			"MyFoobarGame/Variant_Combat/Gameplay",
			"MyFoobarGame/Variant_Combat/Interfaces",
			"MyFoobarGame/Variant_Combat/UI",
			"MyFoobarGame/Variant_SideScrolling",
			"MyFoobarGame/Variant_SideScrolling/AI",
			"MyFoobarGame/Variant_SideScrolling/Gameplay",
			"MyFoobarGame/Variant_SideScrolling/Interfaces",
			"MyFoobarGame/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
