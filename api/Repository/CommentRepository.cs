using System;
using api.Data;
using api.Dtos.Comment;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository;

public class CommentRepository(ApplicationDBContext _context) : ICommentRepository
{
    public async Task<List<Comment>> GetAllAsync()
    {
        return await _context.Comments.Include(comment => comment.AppUser).ToListAsync();
    }

    public async Task<Comment?> GetByIdAsync(int id)
    {
        return await _context.Comments.Include(c => c.AppUser).FirstOrDefaultAsync(comment => comment.Id == id);
    }

    public async Task<Comment?> CreateAsync(Comment comment)
    {
        await _context.Comments.AddAsync(comment);
        await _context.SaveChangesAsync();
        return comment;
    }


public async Task<Comment?> UpdteAsync(int id, Comment comment)
    {
        Comment? existingComment = await _context.Comments.FindAsync(id);


        if(existingComment is null){
            return null;
        }

        existingComment.Title = comment.Title;
        existingComment.Content = comment.Content;

        await _context.SaveChangesAsync();

        return existingComment;

    }

    public async Task<Comment?> DeleteAsync(int id)
    {
        var comment = await _context.Comments.FindAsync(id);

        if(comment is null)
        {
            return null;
        }

        _context.Comments.Remove(comment);

        await _context.SaveChangesAsync();

        return comment;
    }
}
