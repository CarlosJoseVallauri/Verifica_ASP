<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="RISO_011226.Login" MasterPageFile="~/Site.Master" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-5 mb-5">

        <div class="row justify-content-center">

            <div class="col-md-5 col-lg-4">

                <div class="card shadow">

                    <div class="card-header bg-primary text-white text-center">
                        <h4 class="mb-0">Accedi a GamePass</h4>
                    </div>

                    <div class="card-body p-4">

                        <p class="text-secondary text-center mb-4">
                            Inserisci le tue credenziali per accedere alla tua libreria.
                        </p>

                        <!-- Username -->
                        <div class="mb-3">

                            <asp:Label ID="lblUsername"
                                runat="server"
                                Text="Username"
                                AssociatedControlID="txtUsername"
                                CssClass="form-label" />

                            <asp:TextBox ID="txtUsername"
                                runat="server"
                                CssClass="form-control"
                                placeholder="Inserisci username" />

                            <asp:RequiredFieldValidator
                                ID="rfvUsername"
                                runat="server"
                                ControlToValidate="txtUsername"
                                ErrorMessage="Inserisci lo username."
                                CssClass="text-danger small"
                                Display="Dynamic" />

                        </div>

                        <!-- Password -->
                        <div class="mb-3">

                            <asp:Label ID="lblPassword"
                                runat="server"
                                Text="Password"
                                AssociatedControlID="txtPassword"
                                CssClass="form-label" />

                            <asp:TextBox ID="txtPassword"
                                runat="server"
                                TextMode="Password"
                                CssClass="form-control"
                                placeholder="Inserisci password" />

                            <asp:RequiredFieldValidator
                                ID="rfvPassword"
                                runat="server"
                                ControlToValidate="txtPassword"
                                ErrorMessage="Inserisci la password."
                                CssClass="text-danger small"
                                Display="Dynamic" />

                        </div>

                        <!-- Messaggio di errore -->
                        <div class="mb-3">

                            <asp:Label ID="lblMessaggio"
                                runat="server"
                                CssClass="text-danger"
                                EnableViewState="false" />

                        </div>

                        <!-- Pulsante -->
                        <div class="d-grid">

                            <asp:Button ID="btnAccedi"
                                runat="server"
                                Text="Accedi"
                                CssClass="btn btn-primary"
                                OnClick="btnAccedi_Click" />

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </div>
</asp:Content>
