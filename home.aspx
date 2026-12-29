<%@ Page Title="" Language="C#" MasterPageFile="~/lab6.Master" AutoEventWireup="true" CodeBehind="home.aspx.cs" Inherits="Webform2.home" %>
<asp:Content ID="HomeTitle"
    ContentPlaceHolderID="TitleContent"
    runat="server">

    Home Page

</asp:Content>

<asp:Content ID="HomeContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <h1>Welcome</h1>

    <p>
        Thank you for visiting our website.
    </p>

    <p>
        We provide quality web development
        services and innovative digital solutions.
    </p>

    <h2>Our Services</h2>

    <ul>
        <li>Web Application Development</li>
        <li>Software Development</li>
        <li>Database Management</li>
        <li>Technical Consultancy</li>
    </ul>

</asp:Content>