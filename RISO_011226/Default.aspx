<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="RISO_011226._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-5">

        <!-- Intestazione -->
        <div class="text-center mb-5">
            <h1 class="display-4 fw-bold">GamePass</h1>
            <p class="lead text-secondary">
                Scopri i videogiochi più recenti e trova la tua prossima avventura!
            </p>
        </div>

        <div class="row justify-content-center">
            <div class="col-md-12">

                <div class="card shadow">

                    <div class="card-header bg-primary text-white">
                        <h4 class="mb-0">Catalogo videogiochi</h4>
                    </div>

                    <div class="card-body">

                        <div class="table-responsive">

                            <asp:GridView ID="gvGiochi" runat="server"
                                CssClass="table table-bordered table-striped table-hover align-middle"
                                HeaderStyle-CssClass="table-dark"
                                AutoGenerateColumns="false"
                                EmptyDataText="La tabella è vuota">

                                <Columns>

                                    <asp:TemplateField HeaderText="Copertina">
                                        <ItemTemplate>
                                            <asp:Image
                                                runat="server"
                                                ImageUrl='<%# "~/Images/" + Eval("Copertina") %>'
                                                Width="80"
                                                Height="110"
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

                                    <asp:BoundField DataField="Descrizione"
                                        HeaderText="Descrizione" />

                                </Columns>

                            </asp:GridView>

                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
