// File: PathoSoft/Helpers/MdiTabService.cs
// Version: v2026.10.18.10
// Updated: 2026-10-18
// Changes: Reuse MDI tabs and identify results by screen type and current specimen; preserve live editor state when activating existing tabs.

using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace PathoSoft
{
    internal static class MdiTabService
    {
        private sealed class ResultTabState
        {
            public Form Parent;
            public string BaseCaption;
            public string Specimen;
        }

        // Weak keys avoid retaining closed forms or patient data in a static form dictionary.
        // Access is on the WinForms UI thread; no controls or DB connections are shared with workers.
        private static readonly ConditionalWeakTable<Form, ResultTabState> ResultTabs =
            new ConditionalWeakTable<Form, ResultTabState>();

        private static string NormalizeSpecimen(string value)
        {
            return (value ?? string.Empty).Trim().ToUpperInvariant();
        }

        public static frmFromMain FindMainForm()
        {
            foreach (Form form in Application.OpenForms)
            {
                frmFromMain main = form as frmFromMain;
                if (main != null && !main.IsDisposed && !main.Disposing && main.IsMdiContainer)
                    return main;
            }
            return null;
        }

        public static bool IsResultForm(Form form)
        {
            return form is frmKetQuaGPB || form is frmKetQuaFNA || form is frmKQTeBaoPAP;
        }

        public static Form FindOpenForm(Form parent, Type formType)
        {
            if (parent == null || parent.IsDisposed) return null;
            Form active = parent.ActiveMdiChild;
            if (active != null && !active.IsDisposed && !active.Disposing && active.GetType() == formType)
                return active;
            foreach (Form child in parent.MdiChildren)
                if (!child.IsDisposed && !child.Disposing && child.GetType() == formType)
                    return child;
            return null;
        }

        public static void Activate(Form form)
        {
            if (form == null || form.IsDisposed || form.Disposing) return;
            // Do not maximize an existing document: keep its current tab group/split layout.
            if (form.WindowState == FormWindowState.Minimized)
                form.WindowState = FormWindowState.Normal;
            if (!form.Visible) form.Show();
            form.BringToFront();
            form.Activate();
        }

        public static void PrepareResult(Form form, Form parent, string specimen)
        {
            ResultTabState state = ResultTabs.GetValue(form, f => new ResultTabState
            {
                BaseCaption = f.Text,
                Specimen = string.Empty
            });
            state.Parent = parent;
            state.Specimen = NormalizeSpecimen(specimen);
            if (parent != null)
            {
                form.MdiParent = parent;
                form.WindowState = FormWindowState.Maximized;
            }
            SetCaption(form, state);
        }

        public static Form FindOpenResult(Form parent, Type formType, string specimen, Form except = null)
        {
            string code = NormalizeSpecimen(specimen);
            if (code.Length == 0) return null;
            foreach (Form candidate in Application.OpenForms)
            {
                if (ReferenceEquals(candidate, except) || candidate.IsDisposed || candidate.Disposing ||
                    candidate.GetType() != formType) continue;
                ResultTabState state;
                if (!ResultTabs.TryGetValue(candidate, out state)) continue;
                if (!ReferenceEquals(state.Parent, parent)) continue;
                if (string.Equals(state.Specimen, code, StringComparison.OrdinalIgnoreCase))
                    return candidate;
            }
            return null;
        }

        public static string GetCurrentSpecimen(Form form)
        {
            ResultTabState state;
            return ResultTabs.TryGetValue(form, out state) ? state.Specimen : string.Empty;
        }

        public static bool ActivateExistingResult(Form source, string requestedSpecimen)
        {
            ResultTabState state;
            Form parent = ResultTabs.TryGetValue(source, out state) ? state.Parent : source.MdiParent;
            Form existing = FindOpenResult(parent, source.GetType(), requestedSpecimen, source);
            if (existing == null) return false;
            Activate(existing);
            return true;
        }

        public static void SetResultSpecimen(Form form, string specimen)
        {
            ResultTabState state;
            if (!ResultTabs.TryGetValue(form, out state))
            {
                PrepareResult(form, form.MdiParent, specimen);
                return;
            }
            state.Specimen = NormalizeSpecimen(specimen);
            SetCaption(form, state);
        }

        private static void SetCaption(Form form, ResultTabState state)
        {
            string title = form is frmKetQuaGPB ? "KQ GPB" : form is frmKetQuaFNA ? "KQ FNA" : "KQ PAP";
            Control[] names = form.Controls.Find("txtHoTen", true);
            string patient = names.Length == 0 ? string.Empty : PatientNameFormatter.Abbreviate(names[0].Text);
            form.Text = title + (state.Specimen.Length == 0 ? string.Empty : " | " + state.Specimen)
                + (patient.Length == 0 ? string.Empty : " | " + patient);
        }

    }
}
