<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="rating_form.ascx.cs" Inherits="review_app.rating_form" %>

<%-- reusable rating form user control
    
    .
     A page uses it by adding a Register directive for rating_form.ascx


     (TagPrefix uc, TagName rating_form) and then placing a uc:rating_form tag.
     review_tryit.aspx and member_reviews.ascx show working examples.  thats pretty much it                                   --%>

<div style="border: 1px solid #999; padding: 10px; width: 520px;">

    <p>
        Reviewing as: <b><asp:Label ID="lbl_user" runat="server" /></b>
    </p>

    <p>
        Facility ID:
        <asp:TextBox ID="txt_facility_id" runat="server" Width="80px" />

        &nbsp;&nbsp; Rating (1-10):
        <asp:DropDownList ID="ddl_rating" runat="server">
            <asp:ListItem>1</asp:ListItem>
            <asp:ListItem>2</asp:ListItem>
            <asp:ListItem>3</asp:ListItem>
            <asp:ListItem>4</asp:ListItem>
            <asp:ListItem>5</asp:ListItem>
            <asp:ListItem>6</asp:ListItem>
            <asp:ListItem>7</asp:ListItem>
            <asp:ListItem>8</asp:ListItem>
            <asp:ListItem>9</asp:ListItem>
            <asp:ListItem>10</asp:ListItem>
        </asp:DropDownList>
    </p>

    <p>
        Comment (required, max 500 characters):<br />
        <asp:TextBox ID="txt_comment" runat="server" TextMode="MultiLine" Rows="4" Columns="55" />
    </p>

    <p>
        <asp:Button ID="btn_submit" runat="server" Text="Submit review" OnClick="on_submit_click" />
    </p>

    <asp:Label ID="lbl_status" runat="server" />

</div>
