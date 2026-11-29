<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="member_reviews.ascx.cs" Inherits="review_app.member_reviews" %>
<%@ Register TagPrefix="uc" TagName="rating_form" Src="~/rating_form.ascx" %>

<%-- review section for the member page (assignment 6)

     pick a facility from Facilities.xml, see its reviews and average,
     and leave a review with the rating_form user control.
     selected facility + draft review live in session state (session_helper),
     the last facility viewed is kept in a cookie (cookie_helper).            --%>

<h3>Facility reviews</h3>

<p>
    Facility:
    <asp:DropDownList ID="ddl_facility" runat="server" AutoPostBack="true" OnSelectedIndexChanged="on_facility_changed" />
</p>

<p>
    <small>Last facility you viewed (cookie): <asp:Label ID="lbl_cookie_facility" runat="server" /></small>
</p>

<p>
    Average rating: <b><asp:Label ID="lbl_average" runat="server" /></b>
</p>

<asp:Label ID="lbl_review_status" runat="server" />
<asp:BulletedList ID="lst_facility_reviews" runat="server" />

<p><b>Write a review</b></p>

<uc:rating_form ID="rating_form1" runat="server" />
