using System;
using Game;
using Game.Events;
using Game.Messages;
using Game.Persistence;
using Game.State;
using HarmonyLib;
using Network.Steam;
using Steamworks;
using TMPro;
using UI.Builder;
using UI.CompanyWindow;
using UI.Map;
using UnityEngine;

namespace better_ui_mod.Patches;

//TODO transpile or something

/// <summary>
/// Button to go to player's Steam profile
/// </summary>
[HarmonyPatch(typeof(PlayersPanelBuilder), nameof(PlayersPanelBuilder.BuildDetails))]
public class PlayersPanelBuilder_BuildDetails
{
  private static bool Prefix(
	  UIPanelBuilder builder,
	  PlayerId playerId,
	  ref string name,
	  Action close)
  {
    if (!ModEntryPoint.MySettings!.ShowSteamProfileButton)
    {
      return Stuff.EXECUTE_ORIGINAL;
    }

		builder.AddObserver(EventBus.Subscribe((Action<PlayersDidChange>) (_ => Refresh())));
		builder.AddObserver(EventBus.Subscribe((Action<PlayerRecordsDidChange>) (_ => Refresh())));
		builder.AddObserver(EventBus.Subscribe((Action<AccessLevelDidChange>) (_ => Refresh())));
		builder.AddObserver(EventBus.Subscribe((Action<MapWillUnloadEvent>) (_ => close())));
		PlayersPanelBuilder.Entry? entry = PlayersPanelBuilder.FindEntry(playerId);
		if (entry != null)
			name = entry.Name;
		IPlayer? player = entry?.Player;
		PlayerRecord? record = entry?.Record;
		bool canRemove = entry != null && player == null && record.HasValue && StateManager.CheckAuthorizedToSendMessage(new RemovePlayerRecord(playerId.String));
		builder.ConfigureLayout(16f);
		builder.AddLabel(name, text =>
		{
			text.fontSize = 22f;
			text.horizontalAlignment = HorizontalAlignmentOptions.Center;
		});
		builder.VStack(builder3 =>
		{
			builder3.FieldLabelWidth = 120f;
			builder3.AddField("Status", player != null ? "Online" : "Offline");
			if (record.HasValue)
			{
				PlayerRecord valueOrDefault = record.GetValueOrDefault();
				if (player == null)
					builder3.AddField("Last Connected", PlayersPanelBuilder.FormatTime(valueOrDefault.LastConnected));
				builder3.AddField("Role Since", PlayersPanelBuilder.FormatTime(valueOrDefault.AccessLevelChanged));
				builder3.AddField("Steam Name", PlayerText.Name(playerId, PlayersPanelBuilder.SteamNameForId(valueOrDefault.SteamId)));
				builder3.AddField("Steam ID", valueOrDefault.SteamId.ToString("D"));
			}
			if (player == null)
				return;
			builder3.AddField(null, builder3.ButtonStrip(builder4 =>
			{
				builder4.AddButton("Show", (Action) (() =>
				{
					close();
					CameraSelector.shared.JumpToPoint(player.GamePosition, Quaternion.identity, CameraSelector.CameraIdentifier.Strategy);
				}));
				builder4.AddButton("Show on Map", (Action) (() =>
				{
					close();
					MapWindow.Show(player.GamePosition);
				}));
			}));

			// changed:
			
			builder3.AddField(null, builder3.ButtonStrip(builder4 =>
			{
				var steamID = record?.SteamId;
				if (steamID.HasValue)
				{
					builder4.AddButton("Show Steam profile", (Action)(() =>
					{
						SteamFriends.ActivateGameOverlayToWebPage($"https://steamcommunity.com/profiles/{steamID}");
					}));
				}
			}));
			
			// end changed
		});
		string removeName = name;
		builder.HStack(builder5 =>
		{
			if (canRemove)
				builder5.AddButtonMedium("Remove Record...", (Action) (() => PlayersPanelBuilder.ConfirmRemoveRecord(playerId, removeName)));
			builder5.Spacer();
			builder5.AddButtonMedium("Close", close);
		});

		void Refresh()
		{
			if (StateManager.Shared.PlayerRecordsClientManager != null && PlayersPanelBuilder.FindEntry(playerId) == null)
				close();
			else
				builder.Rebuild();
		}

    return Stuff.SKIP_ORIGINAL;
  }
}


  