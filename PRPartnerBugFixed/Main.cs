using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Rage;
using LSPD_First_Response;
using PolicingRedefined.API;
using LSPD_First_Response.Mod.API;

namespace PRPartnerBugFixed
{
    public class Main : Plugin
    {
        public override void Initialize()
        {
            Functions.OnOnDutyStateChanged += OnDutyStateChanged;
            logger("Loaded.");
            //Game.LogTrivial("PRPartnerBugFixed By Mr.KobraX: Loaded.");
        }
        public override void Finally()
        {
            Functions.OnOnDutyStateChanged -= OnDutyStateChanged;
            logger("Cleanup.");
        }
        private void OnDutyStateChanged(bool onDuty)
        {
            if (onDuty)
            {
                //DeveloperTest.Test();
                loopClearLastVehiclePartner();
            }
        }

        private static void logger(string tex)
        {
            Game.LogTrivial("PRPartnerBugFixed By Mr.KobraX: " + tex);
        }
        private static void loopClearLastVehiclePartner()
        {
            GameFiber.StartNew(delegate
            {
                while (true)
                {
                    //int partnercount = 0;
                    GameFiber.Yield();
                    foreach (Ped partner in World.EnumeratePeds().ToArray())
                    {
                        // ped is alive or exists.
                        if (partner == null || !partner.Exists() || !partner.IsAlive)
                            continue;

                        // ped is your partner from PR.
                        if (!PolicingRedefined.API.BackupAPI.IsPedPartner(partner))
                            continue;

                        // ped is not animal or your k9.
                        if (!partner.IsHuman)
                            continue;

                        // when ped is joining pursuit.
                        if (!Functions.IsPedInPursuit(partner))
                            continue;

                        //partnercount++;

                        // get last veh of partner, and veh exists or alive.
                        var lastVehPartner = partner.LastVehicle;
                        if (lastVehPartner == null || !lastVehPartner.Exists() || !lastVehPartner.IsAlive)
                            continue;

                        // wait partner exit vehicle.
                        if (partner.IsInAnyVehicle(false))
                            continue;

                        // clear last vehicle of partner to fixed bug when partner is arresting suspect, player can enter ur vehicle.
                        partner.ClearLastVehicle();
                        logger("Clear last vehicle from partner.");
                    }
                    //Game.DisplaySubtitle("partner in pursuit count: " + partnercount);
                }
            });
        }
    }
 }
