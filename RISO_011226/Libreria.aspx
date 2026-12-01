<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Libreria.aspx.cs" Inherits="RISO_011226.Libreria" MasterPageFile="~/Site.Master" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5">

        <div class="mb-4">
            <h2 class="fw-bold">La mia libreria</h2>
            <p class="text-secondary">
                Tutti i videogiochi che hai aggiunto alla tua raccolta.
            </p>
        </div>

        <div class="card shadow">

            <div class="card-header bg-primary text-white">
                <h4 class="mb-0">I miei videogiochi</h4>
            </div>

            <div class="card-body">

                <asp:Label ID="lblMessaggio"
                    runat="server"
                    CssClass="text-success"
                    EnableViewState="false" />

                <div class="table-responsive">

                    <asp:GridView ID="gvLibreria"
                        runat="server"
                        CssClass="table table-bordered table-striped table-hover align-middle"
                        HeaderStyle-CssClass="table-dark"
                        AutoGenerateColumns="false"
                        EmptyDataText="La tua libreria è ancora vuota."
                        OnRowCommand="gvLibreria_RowCommand">

                        <Columns>

                            <asp:TemplateField HeaderText="Copertina">
                                <ItemTemplate>
                                    <asp:Image
                                        runat="server"
                                        ImageUrl='<%# "~/Images/" + Eval("Copertina") %>'
                                        Width="70"
                                        Height="95"
                                        Style="object-fit: cover;" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="Titolo"
                                HeaderText="Titolo" />

                            <asp:BoundField DataField="AnnoUscita"
                                HeaderText="Anno" />

                            <asp:BoundField DataField="Genere"
                                HeaderText="Genere" />

                            <asp:BoundField DataField="Piattaforma"
                                HeaderText="Piattaforma" />

                            <asp:TemplateField HeaderText="Azioni">
                                <ItemTemplate>
                                    <asp:LinkButton
                                        ID="lnkRimuovi"
                                        runat="server"
                                        Text="Rimuovi"
                                        CssClass="btn btn-sm btn-danger"
                                        CommandName="rimuovi"
                                        CommandArgument='<%# Eval("IdGioco") %>'
                                        OnClientClick="return confirm('Vuoi rimuovere questo gioco dalla tua libreria?');" />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

            </div>
        </div>

    </div>

</asp:Content>